// ShootableLantern.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall
// A lantern hung outside the shed. Arrow.cs calls TakeDamage on whatever it hits,
// so shooting the lantern breaks it: its light goes out and it tells the
// GuardDistraction script to send the guards over. This is the distraction
// that lets the player slip out of the shed.

using UnityEngine;

public class ShootableLantern : MonoBehaviour
{
    [Header("Wiring")]
    public GuardDistraction distraction;    // told when the lantern breaks

    [Header("Break")]
    public Light glow;                      // the lantern light, switched off when broken
    public GameObject brokenHide;           // the flame, hidden when broken
    public AudioClip breakSound;
    [Range(0f, 1f)]
    public float volume = 1f;

    private bool broken = false;

    // Arrow.cs sends this to whatever it hits.
    public void TakeDamage(int amount)
    {
        if (broken)
        {
            return;
        }

        broken = true;

        glow.enabled = false;
        brokenHide.SetActive(false);
        AudioSource.PlayClipAtPoint(breakSound, transform.position, volume);

        distraction.OnLanternBroken(transform);
    }

    public bool IsBroken()
    {
        return broken;
    }
}
