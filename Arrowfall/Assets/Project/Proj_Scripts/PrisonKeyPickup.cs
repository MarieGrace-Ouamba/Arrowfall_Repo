using UnityEngine;

public class PrisonKeyPickup : MonoBehaviour
{
    public string message = "You found an old iron key. It looks like it fits a cell lock...";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameProgress.hasKey = true;       // the prison lock looks at this
            ObjectiveManager.Instance.ShowMessage(message);

            Destroy(gameObject);
        }
    }
}