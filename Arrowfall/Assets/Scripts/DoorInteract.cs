using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
public class DoorInteract : MonoBehaviour
{
    public Transform player;
    public float interactionDistance = 3f;
    public float openAngle = 90f;
    public float rotationSpeed = 180f;
    public bool oppositeHinge = false;

    public bool requiresKey1 = false;
    public bool requiresKey2 = false;
    public bool requiresKey3 = false;

    [Header("Optional quiz or message panel")]
    public GameObject quizPanel;
    public bool closePanelWithE = false;

    private Vector3 hingePosition;
    private Vector3 hingeAxis;
    private Vector3 interactionPosition;
    private float currentAngle;
    private bool isOpen;
    private bool quizShown;

    private CastleQuiz castleQuiz;
    private bool quizWasActive;

    void Start()
    {
        if (quizPanel != null)
        {
            castleQuiz = quizPanel.GetComponent<CastleQuiz>();
            quizPanel.SetActive(false);
        }

        Bounds bounds = GetComponent<MeshFilter>().sharedMesh.bounds;
        Vector3 hinge = bounds.center;

        if (bounds.size.x >= bounds.size.z)
            hinge.x = oppositeHinge ? bounds.max.x : bounds.min.x;
        else
            hinge.z = oppositeHinge ? bounds.max.z : bounds.min.z;

        hingePosition = transform.TransformPoint(hinge);
        hingeAxis = transform.up;
        interactionPosition = transform.TransformPoint(bounds.center);
    }

    void Update()
    {
        // Wait while the quiz or message is active.
        if (quizPanel != null && quizPanel.activeInHierarchy)
        {
            quizWasActive = true;

            if (castleQuiz == null &&
                closePanelWithE &&
                Input.GetKeyDown(KeyCode.E))
            {
                quizPanel.SetActive(false);
            }

            return;
        }

        // Check the result when the quiz closes.
        if (quizWasActive)
        {
            quizWasActive = false;

            if (castleQuiz != null && castleQuiz.QuizPassed)
            {
                isOpen = true;
            }

            return;
        }

        if (player == null)
            return;

        if (Vector3.Distance(player.position, interactionPosition)
            <= interactionDistance && Input.GetKeyDown(KeyCode.E))
        {
            if (requiresKey1 && !KeyPickup.hasKey1)
            {
                Debug.Log("Door locked. Find Key 1.");
            }
            else if (requiresKey2 && !KeyPickup.hasKey2)
            {
                Debug.Log("Door locked. Find Key 2.");
            }
            else if (requiresKey3 && !KeyPickup.hasKey3)
            {
                Debug.Log("Door locked. Find Key 3.");
            }
            else if (castleQuiz != null && !castleQuiz.QuizPassed)
            {
                // Start the quiz without opening the door.
                quizPanel.SetActive(true);
                quizWasActive = true;
                return;
            }
            else
            {
                // Open or close an unlocked door.
                isOpen = !isOpen;
            }
        }

        float targetAngle = isOpen ? openAngle : 0f;

        float nextAngle = Mathf.MoveTowards(
            currentAngle,
            targetAngle,
            rotationSpeed * Time.deltaTime);

        transform.RotateAround(
            hingePosition,
            hingeAxis,
            nextAngle - currentAngle);

        currentAngle = nextAngle;

        // Preserve normal message panels on other doors.
        if (castleQuiz == null &&
            isOpen &&
            !quizShown &&
            quizPanel != null &&
            Mathf.Approximately(currentAngle, openAngle))
        {
            quizShown = true;
            quizPanel.SetActive(true);
        }
    }
}