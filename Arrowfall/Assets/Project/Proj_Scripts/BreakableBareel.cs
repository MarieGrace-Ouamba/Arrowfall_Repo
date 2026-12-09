// BreakableBarrel.cs
// Put this on a barrel. The barrel needs a normal Collider (NOT a trigger) on the same object.
// Arrows already send a "TakeDamage" message to whatever they hit,
// so shooting the barrel a few times makes it disappear.
// If you drag a crystal into "Crystal Inside", the crystal appears when the barrel breaks.

using UnityEngine;

public class BreakableBarrel : MonoBehaviour
{
    public int hitsToBreak = 2;          // how many arrows it takes
    public GameObject crystalInside;     // a crystal hidden in the barrel (can be empty)

    private int hits = 0;

    void Start()
    {
        // The crystal stays invisible until the barrel breaks
        if (crystalInside != null)
        {
            crystalInside.SetActive(false);
        }
    }

    // The arrow calls this when it hits the barrel
    public void TakeDamage(int amount)
    {
        hits = hits + 1;

        if (hits >= hitsToBreak)
        {
            if (crystalInside != null)
            {
                crystalInside.SetActive(true);     // the crystal appears
            }

            gameObject.SetActive(false);           // the barrel disappears
        }
    }
}