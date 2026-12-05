// ShootableKey.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall
// A key that hangs from a rope inside the shed, out of reach.
// It starts frozen in place. Arrow.cs calls TakeDamage on whatever it hits,
// so when an arrow strikes the key it drops to the floor for the player to pick up.

using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ShootableKey : MonoBehaviour
{
    [Header("Drop")]
    public float dropImpulse = 0.5f;        // small downward push so it leaves the rope cleanly
    public GameObject rope;                 // the rope holding the key, hidden when the key is shot down

    [Header("Sound")]
    public AudioClip shotSound;             // optional clink when the key is knocked down
    [Range(0f, 1f)]
    public float shotVolume = 1f;

    private Rigidbody rb;
    private bool isShot = false;
    private float shotTime = 0f;

    void Awake()
    {
        // Hang in place until it is hit.
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.useGravity = false;
    }

    // Arrow.cs sends this to whatever it hits.
    public void TakeDamage(int amount)
    {
        if (isShot)
        {
            return;
        }

        isShot = true;
        shotTime = Time.time;

        // Let go of the rope but stay at the same spot in the world.
        transform.SetParent(null, true);
        rope.SetActive(false);

        // While hanging, the collider is tall so it is easier to hit.
        // Shrink it back to the size of the key itself now that it falls.
        BoxCollider box = GetComponent<BoxCollider>();
        box.center = Vector3.zero;
        box.size = new Vector3(0.35f, 0.5f, 0.35f);

        // Let it fall.
        rb.isKinematic = false;
        rb.useGravity = true;
        rb.AddForce(Vector3.down * dropImpulse, ForceMode.Impulse);

        if (shotSound != null)
        {
            AudioSource.PlayClipAtPoint(shotSound, transform.position, shotVolume);
        }
    }

    // True once the key has been shot down and has come to rest on the floor.
    // ShedEscape uses this so the key cannot be grabbed out of the air.
    public bool HasLanded()
    {
        return isShot && Time.time - shotTime > 0.4f && rb.linearVelocity.sqrMagnitude < 0.25f;
    }
}
