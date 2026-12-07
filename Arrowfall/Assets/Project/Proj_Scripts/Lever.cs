using UnityEngine;
using UnityEngine.InputSystem;

public class Lever : MonoBehaviour
{
    public RotatingWalls walls;       
    public GameObject hint;            //  "Press E to pull the lever"

    private bool playerNear = false;

    void Start()
    {
        hint.SetActive(false);
    }

    void Update()
    {
        // Show the hint only when the player is near and the walls are not moving
        bool canPull = playerNear && !walls.IsTurning();
        hint.SetActive(canPull);

        if (canPull && Keyboard.current.eKey.wasPressedThisFrame)
        {
            walls.Turn();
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