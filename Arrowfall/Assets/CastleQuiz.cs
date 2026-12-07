using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

public class CastleQuiz : MonoBehaviour
{
    public TMP_Text questionText;
    public Button[] answerButtons = new Button[3];

    [Header("Object revealed when the player passes")]
    public GameObject key2;

    [Header("Player Health")]
    public PlayerHealth playerHealth;

    [Header("Movement, camera and shooting scripts")]
    public MonoBehaviour[] controlsToDisable;

    public bool QuizPassed { get; private set; }

    private class Question
    {
        public string text;
        public string[] answers;
        public int correct;

        public Question(string text, string a, string b,
                        string c, int correct)
        {
            this.text = text;
            answers = new string[] { a, b, c };
            this.correct = correct;
        }
    }

    private Question[] questions =
    {
        new Question("Which planet is known as the Red Planet?",
            "Venus", "Mars", "Jupiter", 1),

        new Question("How many sides does a hexagon have?",
            "Five", "Eight", "Six", 2),

        new Question("What is the capital of Norway?",
            "Oslo", "Stockholm", "Copenhagen", 0),

        new Question("Which ocean is the largest?",
            "Atlantic", "Pacific", "Indian", 1),

        new Question("What is the chemical symbol for gold?",
            "Ag", "Fe", "Au", 2)
    };

    private int[] order;
    private int currentQuestion;
    private int correctAnswers;
    private bool finished;
    private bool sessionActive;
    private int openedFrame;

    private float previousTimeScale;
    private CursorLockMode previousCursorLock;
    private bool previousCursorVisible;
    private bool[] previousControlStates;

    void Awake()
    {
        for (int i = 0; i < answerButtons.Length; i++)
        {
            int answerIndex = i;

            answerButtons[i].onClick.AddListener(
                () => Answer(answerIndex));
        }
    }

    void OnEnable()
    {
        if (QuizPassed)
        {
            gameObject.SetActive(false);
            return;
        }

        currentQuestion = 0;
        correctAnswers = 0;
        finished = false;
        openedFrame = Time.frameCount;

        if (key2 != null)
            key2.SetActive(false);

        // Shuffle the questions.
        order = new int[questions.Length];

        for (int i = 0; i < order.Length; i++)
            order[i] = i;

        for (int i = order.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            int temp = order[i];
            order[i] = order[randomIndex];
            order[randomIndex] = temp;
        }

        previousTimeScale = Time.timeScale;
        previousCursorLock = Cursor.lockState;
        previousCursorVisible = Cursor.visible;

        previousControlStates =
            new bool[controlsToDisable.Length];

        for (int i = 0; i < controlsToDisable.Length; i++)
        {
            MonoBehaviour control = controlsToDisable[i];

            if (control == null || control == this)
                continue;

            previousControlStates[i] = control.enabled;
            control.enabled = false;
        }

        sessionActive = true;

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        ShowQuestion();
    }

    void Update()
    {
        // Prevent the opening key from closing the quiz.
        if (Time.frameCount == openedFrame)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            if (!QuizPassed)
            {
                Debug.Log(
                    "Quiz cancelled. Door remains locked.");
            }

            gameObject.SetActive(false);
        }
    }

    void ShowQuestion()
    {
        Question question =
            questions[order[currentQuestion]];

        questionText.text =
            $"Question {currentQuestion + 1} / 5\n" +
            question.text;

        for (int i = 0; i < answerButtons.Length; i++)
        {
            answerButtons[i].gameObject.SetActive(true);

            answerButtons[i]
                .GetComponentInChildren<TMP_Text>().text =
                question.answers[i];
        }
    }

    void Answer(int answerIndex)
    {
        if (finished)
        {
            gameObject.SetActive(false);
            return;
        }

        Question question =
            questions[order[currentQuestion]];

        if (answerIndex == question.correct)
            correctAnswers++;

        currentQuestion++;

        if (currentQuestion < questions.Length)
            ShowQuestion();
        else
            ShowResult();
    }

    void ShowResult()
    {
        finished = true;

        QuizPassed = correctAnswers >= 3;

        // Failed quiz.
        if (!QuizPassed)
        {
            Debug.Log(
                "Quiz failed. Player loses 1/3 health.");

            // Restore player controls before applying damage.
            gameObject.SetActive(false);

            if (playerHealth != null)
            {
                playerHealth.TakeQuizDamage();
            }
            else
            {
                Debug.LogWarning(
                    "PlayerHealth is not assigned!");
            }

            return;
        }

        // Passed quiz.
        Debug.Log("Quiz passed. Door unlocked.");

        questionText.text =
            $"You scored {correctAnswers}/5!\n" +
            "Collect Key 2 to unlock Door 2.";

        if (key2 != null)
            key2.SetActive(true);

        answerButtons[0]
            .GetComponentInChildren<TMP_Text>().text =
            "Continue";

        answerButtons[1].gameObject.SetActive(false);
        answerButtons[2].gameObject.SetActive(false);
    }

    void OnDisable()
    {
        if (!sessionActive)
            return;

        sessionActive = false;

        Time.timeScale = previousTimeScale;
        Cursor.lockState = previousCursorLock;
        Cursor.visible = previousCursorVisible;

        for (int i = 0; i < controlsToDisable.Length; i++)
        {
            if (controlsToDisable[i] != null &&
                controlsToDisable[i] != this)
            {
                controlsToDisable[i].enabled =
                    previousControlStates[i];
            }
        }
    }
}