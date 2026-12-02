// RiddleDoor.cs
// The arena entrance. A riddle blocks the arena door, and once it is solved the boss fight begins.
//   1) The player presses E at the door, reads the riddle and picks one of three answers.
//      The right answer makes the door disappear.
//   2) When the player then walks into the arena, the entrance closes behind him, a sound plays,
//      and a moment later the boss wakes up and his health bar appears.
// Put this on an empty object (call it RiddleLock) with a Box Collider, Is Trigger ticked,
// placed in front of the arena door.

using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class RiddleDoor : MonoBehaviour
{
    [Header("The riddle")]
    [TextArea(2, 4)]
    public string riddle = "The more you take from me, the larger I become. What am I?";
    public string answer1 = "A shadow";
    public string answer2 = "A hole";
    public string answer3 = "A debt";
    public int correctAnswer = 2;        // which answer is right: 1, 2 or 3

    [Header("UI")]
    public GameObject hintObject;        // the "Press E to read the riddle" text
    public GameObject riddlePanel;       // the panel with the riddle and the answers
    public TMP_Text questionText;        // the riddle
    public TMP_Text feedbackText;        // shows "Wrong answer" and so on
    public Button answerButton1;
    public Button answerButton2;
    public Button answerButton3;
    public Button closeButton;

    [Header("The door")]
    public GameObject arenaDoor;         // this object disappears when the riddle is solved

    [Header("The boss")]
    public BossChase bossChase;          // drag the boss here
    public BossAttack bossAttack;        // drag the boss here too
    public BossHealthBar bossBar;        // the boss health bar on the canvas

    [Header("When the fight starts")]
    public Transform arenaEntryPoint;    // an object just inside the arena (the ArenaTrigger works)
    public float entryRadius = 3f;       // how close the player must get to that point
    public GameObject entranceBlocker;   // closes the entrance behind the player (leave empty for none)
    public AudioSource entranceSound;    // plays when the fight starts (leave empty for none)
    public float fightDelay = 2f;        // seconds between the sound and the boss waking up

    private bool playerNear = false;     // is the player at the riddle door?
    private bool panelOpen = false;
    private bool solved = false;
    private bool doorOpen = false;
    private bool fightStarted = false;

    private Transform playerTransform;

    // The player's scripts, which we switch off while the riddle is open
    private PlayerMovement movement;
    private PlayerLook look;
    private BowShoot bow;

    void Start()
    {
        Debug.Log("RiddleDoor: Start ran on " + name);

        // Tell the person which slots are empty, instead of crashing later
        if (bossChase == null || bossAttack == null || bossBar == null || arenaEntryPoint == null)
        {
            Debug.LogWarning("RiddleDoor on " + name + ": fill in Boss Chase, Boss Attack, Boss Bar and Arena Entry Point.");
        }

        // Connect each button to its method
        answerButton1.onClick.AddListener(PickAnswer1);
        answerButton2.onClick.AddListener(PickAnswer2);
        answerButton3.onClick.AddListener(PickAnswer3);
        closeButton.onClick.AddListener(ClosePanel);

        // Put the riddle and the three answers on the screen
        questionText.text = riddle;
        answerButton1.GetComponentInChildren<TMP_Text>().text = answer1;
        answerButton2.GetComponentInChildren<TMP_Text>().text = answer2;
        answerButton3.GetComponentInChildren<TMP_Text>().text = answer3;

        // Hide the UI at the start
        hintObject.SetActive(false);
        riddlePanel.SetActive(false);

        // Keep the boss asleep until the fight starts
        if (bossChase != null)
        {
            bossChase.enabled = false;
        }

        if (bossAttack != null)
        {
            bossAttack.enabled = false;
        }

        // The entrance stays open until the fight starts
        if (entranceBlocker != null)
        {
            entranceBlocker.SetActive(false);
        }

        // Find the player and the player's scripts
        GameObject player = GameObject.FindWithTag("Player");
        playerTransform = player.transform;
        movement = player.GetComponent<PlayerMovement>();
        look = player.GetComponentInChildren<PlayerLook>();
        bow = player.GetComponentInChildren<BowShoot>();
    }

    void Update()
    {
        if (!solved)
        {
            RiddleUpdate();
        }
        else if (doorOpen && !fightStarted)
        {
            WatchForArenaEntry();
        }
    }

    // ---------------- Part 1: the riddle ----------------

    void RiddleUpdate()
    {
        if (Keyboard.current == null)
        {
            return;
        }

        if (!panelOpen)
        {
            // Show "Press E" only when the player is close
            hintObject.SetActive(playerNear);

            if (playerNear && Keyboard.current.eKey.wasPressedThisFrame)
            {
                OpenPanel();
            }
        }
        else if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ClosePanel();
        }
    }

    // Unity calls these when something enters or leaves the trigger box
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("RiddleDoor: trigger entered by " + other.name + " (tag " + other.tag + ")");
        if (IsPlayer(other))
        {
            playerNear = true;
            Debug.Log("RiddleDoor: player is near, hint should show");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (IsPlayer(other))
        {
            playerNear = false;
        }
    }

    // True if the collider belongs to the player, even if it sits on a child object
    bool IsPlayer(Collider other)
    {
        return other.CompareTag("Player") || other.GetComponentInParent<PlayerMovement>() != null;
    }

    void OpenPanel()
    {
        panelOpen = true;

        feedbackText.text = "";
        hintObject.SetActive(false);
        riddlePanel.SetActive(true);

        FreezePlayer();
    }

    void ClosePanel()
    {
        panelOpen = false;
        riddlePanel.SetActive(false);

        UnfreezePlayer();
    }

    // One small method per answer button
    void PickAnswer1() { Check(1); }
    void PickAnswer2() { Check(2); }
    void PickAnswer3() { Check(3); }

    void Check(int number)
    {
        if (solved)
        {
            return;
        }

        if (number == correctAnswer)
        {
            solved = true;
            feedbackText.text = "Correct! The door opens.";
            Invoke("OpenDoor", 1.5f);     // wait 1.5 seconds so the player can read the message
        }
        else
        {
            feedbackText.text = "Wrong answer. Think again.";
        }
    }

    void OpenDoor()
    {
        riddlePanel.SetActive(false);
        hintObject.SetActive(false);
        arenaDoor.SetActive(false);       // the door disappears

        UnfreezePlayer();

        doorOpen = true;                  // now we wait for the player to walk into the arena
    }

    // ---------------- Part 2: the boss fight ----------------

    // Checks every frame whether the player has walked far enough into the arena
    void WatchForArenaEntry()
    {
        if (arenaEntryPoint == null)
        {
            return;
        }

        float distance = Vector3.Distance(playerTransform.position, arenaEntryPoint.position);

        if (distance <= entryRadius)
        {
            StartFight();
        }
    }

    void StartFight()
    {
        fightStarted = true;

        // Close the entrance behind the player
        if (entranceBlocker != null)
        {
            entranceBlocker.SetActive(true);
        }

        if (entranceSound != null)
        {
            entranceSound.Play();
        }

        Invoke("WakeBoss", fightDelay);
    }

    void WakeBoss()
    {
        if (bossBar != null)
        {
            bossBar.Show();
        }

        if (bossChase != null)
        {
            bossChase.enabled = true;
        }

        if (bossAttack != null)
        {
            bossAttack.enabled = true;
        }
    }

    // Hook this up to the Boss Health "On Death" event.
    public void EndFight()
    {
        if (bossBar != null)
        {
            bossBar.Hide();
        }

        if (entranceBlocker != null)
        {
            entranceBlocker.SetActive(false);
        }
    }

    // ---------------- Helpers ----------------

    // Stops the player from moving, looking and shooting, and shows the mouse
    void FreezePlayer()
    {
        movement.enabled = false;
        look.enabled = false;
        bow.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    // Gives the controls back and hides the mouse again
    void UnfreezePlayer()
    {
        movement.enabled = true;
        look.enabled = true;
        bow.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Select RiddleLock in the Scene view to see a red circle where the fight will start
    void OnDrawGizmosSelected()
    {
        if (arenaEntryPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(arenaEntryPoint.position, entryRadius);
        }
    }
}