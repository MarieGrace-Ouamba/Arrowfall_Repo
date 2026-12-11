// When the player touches it, the arrows become stronger for the rest of the level.

using UnityEngine;

public class UpgradeCrystal : MonoBehaviour
{
    public float spinSpeed = 45f;
    public string message = "The crystal's power flows into your arrows!";

    void Update()
    {
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameProgress.arrowUpgraded = true;    
            ObjectiveManager.Instance.ShowMessage(message);

            Destroy(gameObject);
        }
    }
}