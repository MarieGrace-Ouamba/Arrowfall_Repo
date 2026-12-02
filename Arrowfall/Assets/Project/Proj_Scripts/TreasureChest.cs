// TreasureChest.cs
// Put this on the chest. It needs a Box Collider with Is Trigger ticked, a bit bigger than the chest,
// so the player can stand next to it. Press E to open it once.
// Reward: the player is healed (full health by default) and a message appears.

using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TreasureChest : MonoBehaviour
{
    [Header("Reward")]
    [Range(0f, 1f)]
    public float healPercent = 1f;          // 1 = heals to full, 0.5 = half of max health
    public string rewardMessage = "You found a hidden treasure! Health restored.";

    [Header("UI (under the canvas)")]
    public GameObject hintObject;           // "Press E to open the chest"
    public TMP_Text messageText;            // shows the reward message for a few seconds

    [Header("Looks and sound (all optional)")]
    public Transform lid;                   // the lid of the chest, it swings open
    public AudioClip openSound;

    private bool playerNear = false;
    private bool opened = false;
    private PlayerHealth playerHealth;

    void Start()
    {
        if (hintObject != null)
        {
            hintObject.SetActive(false);
        }

        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (opened || Keyboard.current == null)
        {
            return;
        }

        if (hintObject != null)
        {
            hintObject.SetActive(playerNear);
        }

        if (playerNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            Open();
        }
    }

    void Open()
    {
        opened = true;

        if (hintObject != null)
        {
            hintObject.SetActive(false);
        }

        if (lid != null)
        {
            lid.localRotation = Quaternion.Euler(-100f, 0f, 0f);   // swing the lid open
        }

        if (openSound != null)
        {
            AudioSource.PlayClipAtPoint(openSound, transform.position);
        }

        if (playerHealth != null)
        {
            int amount = Mathf.RoundToInt(playerHealth.maxHealth * healPercent);
            playerHealth.Heal(amount);
        }

        if (messageText != null)
        {
            messageText.text = rewardMessage;
            messageText.gameObject.SetActive(true);
            Invoke("HideMessage", 4f);
        }
    }

    void HideMessage()
    {
        if (messageText != null)
        {
            messageText.gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();

        if (health != null)
        {
            playerNear = true;
            playerHealth = health;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.GetComponentInParent<PlayerHealth>() != null)
        {
            playerNear = false;

            if (hintObject != null)
            {
                hintObject.SetActive(false);
            }
        }
    }
}