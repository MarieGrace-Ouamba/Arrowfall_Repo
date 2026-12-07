using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TreasureChest : MonoBehaviour
{
    public GameObject hint;          // "Press E to recover the villagers' gold"
    public TMP_Text message;         // "You found the villagers' stolen gold!"
    public Animator animator;       
    public float messageDelay = 1f; 

    private bool playerNear = false;
    private bool opened = false;

    void Start()
    {
        hint.SetActive(false);
        message.gameObject.SetActive(false);
    }

    void Update()
    {
        if (opened)
        {
            return;
        }

        hint.SetActive(playerNear);

        if (playerNear && Keyboard.current.eKey.wasPressedThisFrame)
        {
            opened = true;
            hint.SetActive(false);

            animator.SetTrigger("Open");               
            Invoke("ShowMessage", messageDelay);       // show the message after the animation
        }
    }

    void ShowMessage()
    {
        message.gameObject.SetActive(true);
        Invoke("HideMessage", 4f);                     // hide it again after 4 seconds
    }

    void HideMessage()
    {
        message.gameObject.SetActive(false);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerNear = false;
        }
    }
}