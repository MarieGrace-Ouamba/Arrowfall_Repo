
using UnityEngine;

public class SecretWall : MonoBehaviour
{
    public int hitsToBreak = 3;          // how many arrows it takes
    public AudioClip hitSound;           // optional: plays on every hit
    public AudioClip breakSound;         // optional: plays when it breaks
    public GameObject breakEffect;       // optional: a particle effect prefab (dust, rubble)

    private int hits = 0;

    // Arrow.cs sends this message when it hits the wall
    public void TakeDamage(int amount)
    {
        hits++;

        if (hits < hitsToBreak)
        {
            if (hitSound != null)
            {
                AudioSource.PlayClipAtPoint(hitSound, transform.position);
            }

            return;
        }

        Break();
    }

    void Break()
    {
        if (breakSound != null)
        {
            AudioSource.PlayClipAtPoint(breakSound, transform.position);
        }

        if (breakEffect != null)
        {
            Instantiate(breakEffect, transform.position, transform.rotation);
        }

        gameObject.SetActive(false);     // the wall disappears and the secret room opens
    }
}