// NumberPuzzle.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall
// The puzzle that opens the castle gate.
// A number appears on screen and the player has to shoot the target with that
// number before the timer runs out. There are a few warm-up rounds, then the
// main rounds, which get faster. Too many misses restart the main rounds.
// The whole puzzle runs as one coroutine (RunPuzzle), read from top to bottom.

using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class NumberPuzzle : MonoBehaviour
{
    // What happened in the current round.
    enum Result
    {
        None,
        Correct,
        Wrong,
        TimeUp
    }

    [Header("Gate")]
    public GateController gate;

    [Header("UI")]
    public GameObject panel;
    public Image panelImage;
    public TMP_Text displayText;            // the big number
    public Image ruleBadge;
    public TMP_Text ruleText;
    public GameObject timerBar;
    public Image timerFill;
    public TMP_Text progressText;
    public TMP_Text messageText;

    [Header("Text")]
    public string instruction = "HIT";

    [Header("Colors")]
    public Color panelColor = new Color(0f, 0f, 0f, 0f);
    public Color correctColor = new Color(0.2f, 0.75f, 0.3f, 0.85f);
    public Color wrongColor = new Color(0.85f, 0.15f, 0.15f, 0.85f);
    public Color timerColor = Color.white;
    public Color timerLowColor = new Color(0.9f, 0.2f, 0.2f);

    [Header("Start Condition")]
    public bool waitForGuards = true;       // the guards at the gate must be defeated first
    public EnemyHealth[] guards;
    public string guardsClearedMessage = "Outside guards eliminated";
    public float messageTime = 2.5f;
    public int startCountdown = 3;

    [Header("Enemies During Puzzle")]
    public EnemySpawner spawner;
    public bool spawnDuringWarmup = false;

    [Header("Visibility")]
    public float showDistance = 25f;        // the puzzle only shows and runs when the player is this close

    [Header("Rounds")]
    public int warmupRounds = 2;
    public int mainRounds = 6;
    public int maxMisses = 3;
    [Range(2, 4)]
    public int highestNumber = 4;

    [Header("Difficulty")]
    public float startRoundTime = 6f;       // seconds allowed in the first main round
    public float endRoundTime = 2.5f;       // seconds allowed in the last main round
    public int shuffleFromRound = 4;        // from this main round on, the targets swap numbers
    public bool timeoutCountsAsMiss = true;

    [Header("Timing")]
    public float pauseBetweenRounds = 0.8f;

    [Header("Sound")]
    public AudioClip correctSound;          // optional
    public AudioClip wrongSound;            // optional
    public AudioClip solvedSound;           // optional
    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private Transform player;
    private bool panelWanted = false;
    private float forceShowUntil = 0f;

    private bool acceptingHits = false;
    private Result pendingResult = Result.None;
    private int answer;
    private int lastNumber = 0;

    private bool inWarmup = true;
    private int warmupDone = 0;
    private int mainDone = 0;
    private int misses = 0;

    private NumberTarget[] targets;
    private int[] originalNumbers;

    private float flashAmount = 0f;
    private Color flashColor;
    private float popAmount = 0f;

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>().transform;

        // Remember which number each target starts with, so they can be put back after a shuffle.
        targets = FindObjectsByType<NumberTarget>(FindObjectsSortMode.None);
        originalNumbers = new int[targets.Length];
        for (int i = 0; i < targets.Length; i++)
        {
            originalNumbers[i] = targets[i].number;
        }

        ShowRoundUI(false);
        displayText.text = "";
        messageText.text = "";
        panel.SetActive(false);

        StartCoroutine(RunPuzzle());
    }

    void Update()
    {
        AnimateFlash();
        AnimatePop();

        // Show the panel only when the puzzle wants it and the player is close enough.
        bool show = panelWanted && (IsPlayerNear() || Time.time < forceShowUntil);

        if (panel.activeSelf != show)
        {
            panel.SetActive(show);
        }
    }

    // The whole puzzle, from start to finish.
    IEnumerator RunPuzzle()
    {
        // 1. Wait until the guards at the gate are dead.
        if (waitForGuards && guards.Length > 0)
        {
            while (GuardsAlive() > 0)
            {
                yield return null;
            }

            panelWanted = true;
            displayText.text = "";
            messageText.text = guardsClearedMessage;
            forceShowUntil = Time.time + messageTime;
            yield return new WaitForSeconds(messageTime);
        }

        panelWanted = true;
        displayText.text = "";
        messageText.text = "";

        // 2. Wait until the player walks up to the gate.
        while (!IsPlayerNear())
        {
            yield return null;
        }

        // 3. Countdown.
        for (int i = startCountdown; i > 0; i--)
        {
            displayText.text = i.ToString();
            messageText.text = "Get ready";
            Pop();
            yield return new WaitForSeconds(1f);
        }

        ShowRoundUI(true);

        if (spawnDuringWarmup)
        {
            spawner.StartSpawning();
        }

        // 4. Warm-up rounds: no timer, and a miss just repeats the round.
        inWarmup = true;
        warmupDone = 0;

        while (warmupDone < warmupRounds)
        {
            SetUpRound(0f, false);
            yield return StartCoroutine(WaitForResult(0f));

            if (pendingResult == Result.Correct)
            {
                Correct();
                warmupDone++;
                messageText.text = "Correct!";
            }
            else
            {
                Miss();
                messageText.text = "Wrong! Try again";
            }

            UpdateProgress();
            yield return new WaitForSeconds(pauseBetweenRounds);
        }

        if (warmupRounds > 0)
        {
            ShowRoundUI(false);
            displayText.text = "";
            messageText.text = "Warm-up done!";
            yield return new WaitForSeconds(messageTime);
            ShowRoundUI(true);
        }

        // 5. Main rounds: timed, with extra guards arriving.
        spawner.StartSpawning();

        inWarmup = false;
        mainDone = 0;
        misses = 0;

        while (mainDone < mainRounds)
        {
            // The time allowed shrinks from startRoundTime to endRoundTime over the rounds.
            float progress = 1f;
            if (mainRounds > 1)
            {
                progress = (float)mainDone / (mainRounds - 1);
            }
            float roundTime = Mathf.Lerp(startRoundTime, endRoundTime, progress);

            bool shuffle = shuffleFromRound > 0 && (mainDone + 1) >= shuffleFromRound;

            SetUpRound(roundTime, shuffle);
            yield return StartCoroutine(WaitForResult(roundTime));

            if (pendingResult == Result.Correct)
            {
                Correct();
                mainDone++;
                messageText.text = "Correct!";
                UpdateProgress();
                yield return new WaitForSeconds(pauseBetweenRounds);
                continue;
            }

            // Wrong target, or out of time.
            Miss();

            string message = "Wrong!";
            if (pendingResult == Result.TimeUp)
            {
                message = "Too slow!";
            }

            if (pendingResult == Result.Wrong || timeoutCountsAsMiss)
            {
                misses++;
            }

            if (misses >= maxMisses)
            {
                // Too many misses: the main rounds start again from zero.
                mainDone = 0;
                misses = 0;
                UpdateProgress();
                messageText.text = maxMisses + " misses! Starting over";
                yield return new WaitForSeconds(messageTime);
            }
            else
            {
                UpdateProgress();
                messageText.text = message;
                yield return new WaitForSeconds(pauseBetweenRounds);
            }
        }

        // 6. All rounds done.
        Solve();
    }

    // Waits until a target is hit or the time runs out. A roundTime of 0 means no timer.
    IEnumerator WaitForResult(float roundTime)
    {
        pendingResult = Result.None;
        acceptingHits = true;
        float timeLeft = roundTime;

        while (pendingResult == Result.None)
        {
            // The timer only runs while the player is at the gate.
            if (roundTime > 0f && IsPlayerNear())
            {
                timeLeft -= Time.deltaTime;
                UpdateTimerBar(timeLeft, roundTime);

                if (timeLeft <= 0f)
                {
                    pendingResult = Result.TimeUp;
                }
            }

            yield return null;
        }

        acceptingHits = false;
    }

    // Picks the number for a new round and puts it on screen.
    void SetUpRound(float roundTime, bool shuffle)
    {
        if (shuffle)
        {
            ShuffleTargets();
        }
        else
        {
            RestoreTargets();
        }

        // Pick a number that is different from the last one.
        answer = Random.Range(1, highestNumber + 1);
        while (answer == lastNumber)
        {
            answer = Random.Range(1, highestNumber + 1);
        }
        lastNumber = answer;

        ruleText.text = instruction;
        displayText.text = answer.ToString();

        if (shuffle)
        {
            messageText.text = "The targets have moved!";
        }
        else
        {
            messageText.text = "";
        }

        timerBar.SetActive(roundTime > 0f);
        UpdateTimerBar(roundTime, roundTime);
        UpdateProgress();
        Pop();
    }

    // Swaps the numbers on the targets around at random.
    void ShuffleTargets()
    {
        int[] numbers = new int[originalNumbers.Length];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = originalNumbers[i];
        }

        for (int i = numbers.Length - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            int temp = numbers[i];
            numbers[i] = numbers[j];
            numbers[j] = temp;
        }

        ApplyNumbers(numbers);
    }

    void RestoreTargets()
    {
        ApplyNumbers(originalNumbers);
    }

    void ApplyNumbers(int[] numbers)
    {
        for (int i = 0; i < targets.Length; i++)
        {
            targets[i].number = numbers[i];
            targets[i].label.text = numbers[i].ToString();
        }
    }

    // Called by a NumberTarget when an arrow hits it.
    public void TargetHit(NumberTarget target)
    {
        if (!acceptingHits || pendingResult != Result.None)
        {
            return;
        }

        if (target.number == answer)
        {
            pendingResult = Result.Correct;
        }
        else
        {
            pendingResult = Result.Wrong;
        }
    }

    void Correct()
    {
        PlaySound(correctSound);
        Flash(correctColor);
    }

    void Miss()
    {
        PlaySound(wrongSound);
        Flash(wrongColor);
    }

    void Solve()
    {
        spawner.StopSpawning();

        RestoreTargets();
        ShowRoundUI(false);
        displayText.text = "";
        messageText.text = "";
        panelWanted = false;
        PlaySound(solvedSound);

        gate.Open();
    }

    bool IsPlayerNear()
    {
        return Vector3.Distance(player.position, transform.position) <= showDistance;
    }

    int GuardsAlive()
    {
        int alive = 0;
        foreach (EnemyHealth guard in guards)
        {
            if (!guard.IsDead())
            {
                alive++;
            }
        }
        return alive;
    }

    // Shows or hides the parts of the panel that are only used during a round.
    void ShowRoundUI(bool visible)
    {
        ruleBadge.gameObject.SetActive(visible);
        progressText.gameObject.SetActive(visible);

        if (!visible)
        {
            timerBar.SetActive(false);
        }
    }

    void UpdateTimerBar(float timeLeft, float roundTime)
    {
        if (roundTime <= 0f)
        {
            return;
        }

        float left = Mathf.Clamp01(timeLeft / roundTime);
        timerFill.fillAmount = left;

        // The bar turns red for the last third.
        if (left < 0.33f)
        {
            timerFill.color = timerLowColor;
        }
        else
        {
            timerFill.color = timerColor;
        }
    }

    // Writes the progress line: "Warm-up 1 / 2", or dots for the main rounds and an X per miss.
    void UpdateProgress()
    {
        if (inWarmup)
        {
            progressText.text = "Warm-up " + Mathf.Min(warmupDone + 1, warmupRounds) + " / " + warmupRounds;
            return;
        }

        string text = "";
        for (int i = 0; i < mainRounds; i++)
        {
            if (i > 0)
            {
                text += " ";
            }

            if (i < mainDone)
            {
                text += "●";
            }
            else
            {
                text += "○";
            }
        }

        if (misses > 0)
        {
            text += "     ";
            for (int i = 0; i < misses; i++)
            {
                text += "X";
            }
        }

        progressText.text = text;
    }

    // Colours the panel for a moment, then lets it fade back.
    void Flash(Color color)
    {
        flashColor = color;
        flashAmount = 1f;
    }

    void AnimateFlash()
    {
        flashAmount = Mathf.Max(0f, flashAmount - Time.deltaTime * 2.5f);
        panelImage.color = Color.Lerp(panelColor, flashColor, flashAmount);
    }

    // Makes the big number jump in size for a moment.
    void Pop()
    {
        popAmount = 1f;
    }

    void AnimatePop()
    {
        popAmount = Mathf.Max(0f, popAmount - Time.deltaTime * 4f);
        displayText.rectTransform.localScale = Vector3.one * (1f + 0.25f * popAmount);
    }

    // The sound slots are optional, so only play one that has been filled in.
    void PlaySound(AudioClip clip)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, transform.position, soundVolume);
        }
    }
}
