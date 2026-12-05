// ShedEscape.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall
// The shed escape at the very start of Level 1.
// The player wakes locked inside the shed. A key hangs out of reach. The player
// shoots it down (ShootableKey), walks onto it to pick it up, then unlocks the door.
// The only text shown is the prompt at the door.

using UnityEngine;
using TMPro;

public class ShedEscape : MonoBehaviour
{
    [Header("References")]
    public TMP_Text promptText;             // the text line at the bottom of the screen
    public GateController door;             // the shed door
    public Transform doorPoint;             // where the player stands to use the door
    public ShootableKey key;                // the hanging key
    public GameObject doorwayBlocker;       // invisible wall in the doorway, removed when the door opens

    [Header("Reach")]
    public float doorRange = 3f;            // how close counts as "at the door"
    public float keyRange = 2.5f;           // how close counts as "on the fallen key"

    [Header("Prompt")]
    public string promptUnlock = "Unlock with key";

    [Header("Sound")]
    public AudioClip pickupSound;           // optional
    public AudioClip unlockSound;           // optional
    [Range(0f, 1f)]
    public float volume = 1f;

    private Transform player;
    private bool hasKey = false;
    private bool doorOpened = false;

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>().transform;
    }

    void Update()
    {
        // Nothing here can be used once the door is open, or while the game is paused or over.
        if (doorOpened || Time.timeScale == 0f)
        {
            promptText.text = "";
            return;
        }

        // The key is picked up by walking onto it, but only after it has landed.
        if (!hasKey && key.HasLanded() && NearKey())
        {
            PickUpKey();
            return;
        }

        if (!NearDoor())
        {
            promptText.text = "";
            return;
        }

        promptText.text = promptUnlock;

        if (hasKey && Input.GetKeyDown(KeyCode.E))
        {
            UnlockDoor();
        }
    }

    bool NearKey()
    {
        return Vector3.Distance(player.position, key.transform.position) <= keyRange;
    }

    bool NearDoor()
    {
        // Compare on the ground plane so the door's height does not matter.
        Vector3 playerSpot = player.position;
        Vector3 doorSpot = doorPoint.position;
        playerSpot.y = 0f;
        doorSpot.y = 0f;

        return Vector3.Distance(playerSpot, doorSpot) <= doorRange;
    }

    void PickUpKey()
    {
        hasKey = true;
        key.gameObject.SetActive(false);
        PlaySound(pickupSound, player.position);
    }

    void UnlockDoor()
    {
        doorOpened = true;
        PlaySound(unlockSound, doorPoint.position);

        door.Open();

        // Let the player walk out as the door swings.
        doorwayBlocker.SetActive(false);

        promptText.text = "";
    }

    // The sound slots are optional, so only play one that has been filled in.
    void PlaySound(AudioClip clip, Vector3 position)
    {
        if (clip != null)
        {
            AudioSource.PlayClipAtPoint(clip, position, volume);
        }
    }
}
