// When the player walks into the box, a message appears on the screen (only the first time).

using UnityEngine;

public class MessageTrigger : MonoBehaviour
{
    [TextArea(1, 3)]
    public string message = "What can possibly be in this room?";

    private bool shown = false;

    void OnTriggerEnter(Collider other)
    {
        if (shown)
        {
            return;
        }

        if (other.CompareTag("Player"))
        {
            shown = true;
            ObjectiveManager.Instance.ShowMessage(message);
        }
    }
}