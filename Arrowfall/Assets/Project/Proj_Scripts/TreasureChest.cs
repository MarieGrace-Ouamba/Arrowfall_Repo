using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class TreasureChest : MonoBehaviour
{
    public GameObject hint;          // "Press E to recover the villagers' gold"
    public TMP_Text message;         // "You found the villagers' stolen gold!"
    public Animator animator;        
    public float messageDelay = 1f;  

    [Header("The ending")]
    public SymbolLock symbolLock;  
    public float winDelay = 2f;      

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

            animator.SetTrigger("Open");               // plays your opening animation
            Invoke("ShowMessage", messageDelay);       // show the message after the animation
        }
    }

    void ShowMessage()
    {
        message.gameObject.SetActive(true);
        Invoke("HideMessage", winDelay);               // hide it when the win screen appears
        Invoke("Win", winDelay);                       // the game ends
    }

    void HideMessage()
    {
        message.gameObject.SetActive(false);
    }

    // Shows the win screen
    void Win()
    {
        if (symbolLock != null)
        {
            symbolLock.ShowWinPanel();
        }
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