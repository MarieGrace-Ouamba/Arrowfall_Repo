// Placed in front of the wall that hides the secret library.
// If the player has enough rubies, the wall disappears. If not, a message says so.

using UnityEngine;

public class RubyWall : MonoBehaviour
{
    public GameObject wall;           
    public int rubiesNeeded = 3;
    public float openDelay = 2f;      // seconds between the message and the wall disappearing

    private bool opened = false;

    void OnTriggerEnter(Collider other)
    {
        if (opened || !other.CompareTag("Player"))
        {
            return;
        }

        if (GameProgress.rubies >= rubiesNeeded)
        {
            opened = true;
            ObjectiveManager.Instance.ShowMessage("Use your rubies!");
            Invoke("OpenWall", openDelay);
        }
        else
        {
            ObjectiveManager.Instance.ShowMessage(
                "Not enough rubies. (" + GameProgress.rubies + "/" + rubiesNeeded + ")");
        }
    }

    void OpenWall()
    {
        wall.SetActive(false);
    }
}