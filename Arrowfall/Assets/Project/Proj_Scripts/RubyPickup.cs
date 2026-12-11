using UnityEngine;

public class RubyPickup : MonoBehaviour
{
    public float spinSpeed = 90f;
    public int rubiesNeeded = 3;       

    void Update()
    {
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameProgress.rubies = GameProgress.rubies + 1;

            ObjectiveManager.Instance.ShowMessage(
                "Ruby found! " + GameProgress.rubies + "/" + rubiesNeeded);

            Destroy(gameObject);
        }
    }
}