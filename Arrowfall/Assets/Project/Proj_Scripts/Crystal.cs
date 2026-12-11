//When the player touches it, the player is healed and the crystal disappears.

using UnityEngine;

public class Crystal : MonoBehaviour
{
    public float spinSpeed = 90f;
    public int healAmount = 25;      

    void Update()
    {
        // Spin around the up axis
        transform.Rotate(0, spinSpeed * Time.deltaTime, 0);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
            health.Heal(healAmount);

            Destroy(gameObject);
        }
    }
}