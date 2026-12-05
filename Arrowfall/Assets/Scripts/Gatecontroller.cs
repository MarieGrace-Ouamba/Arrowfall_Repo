// GateController.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall
// Swings doors open from their closed position.
// Opens when the player presses the open key, or when another script calls Open()
// (the number puzzle opens the castle gate, the shed escape opens the shed door).
// Each door turns by its own open angle, so one can swing left and the other right.

using System.Collections;
using UnityEngine;

public class GateController : MonoBehaviour
{
    [System.Serializable]
    public class Door
    {
        public Transform door;              // one half of the gate
        public float openAngle = 90f;       // degrees to swing; use a negative value for the other half
    }

    [Header("Doors")]
    public Door[] doors;

    [Header("Opening")]
    public KeyCode openKey = KeyCode.G;
    public bool keyCanOpen = true;          // turn off once a puzzle should be the only way in
    public float openTime = 2f;             // seconds for the doors to swing fully open

    [Header("Sound")]
    public AudioClip openSound;             // optional creak when the gate starts opening
    [Range(0f, 1f)]
    public float soundVolume = 1f;

    private Quaternion[] closedRotations;
    private Quaternion[] openRotations;
    private bool isOpen = false;

    void Start()
    {
        closedRotations = new Quaternion[doors.Length];
        openRotations = new Quaternion[doors.Length];

        for (int i = 0; i < doors.Length; i++)
        {
            // The rotation each door has in the scene is its closed position.
            closedRotations[i] = doors[i].door.localRotation;

            // Turning around the up axis keeps the door upright.
            openRotations[i] = Quaternion.Euler(0f, doors[i].openAngle, 0f) * closedRotations[i];
        }
    }

    void Update()
    {
        if (keyCanOpen && Input.GetKeyDown(openKey))
        {
            Open();
        }
    }

    // Called by the open key, or by any other script that should open the gate.
    public void Open()
    {
        if (isOpen)
        {
            return;
        }

        isOpen = true;

        if (openSound != null)
        {
            AudioSource.PlayClipAtPoint(openSound, transform.position, soundVolume);
        }

        StartCoroutine(Swing());
    }

    public bool IsOpen()
    {
        return isOpen;
    }

    // Turns the doors a little every frame until openTime has passed.
    IEnumerator Swing()
    {
        float time = 0f;

        while (time < openTime)
        {
            time += Time.deltaTime;

            // Starts slowly, speeds up, then settles, like a heavy gate.
            float progress = Mathf.SmoothStep(0f, 1f, time / openTime);

            for (int i = 0; i < doors.Length; i++)
            {
                doors[i].door.localRotation = Quaternion.Slerp(closedRotations[i], openRotations[i], progress);
            }

            yield return null;
        }
    }
}
