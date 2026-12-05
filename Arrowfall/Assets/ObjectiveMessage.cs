using UnityEngine;
using UnityEngine.InputSystem;

public class ObjectiveMessage : MonoBehaviour
{
    private void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E pressed - hiding objective");
            gameObject.SetActive(false);
        }
    }
}