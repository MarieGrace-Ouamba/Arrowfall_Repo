// WindowBlocker.cs
// Rayan Alduhaiman
// IT 485/585 - ArrowFall
// Stops the player climbing out of a shed window, without putting a wall in it.
// There is no collider here, so arrows fly through and the bow's aim is not blocked.
// The object sits in the middle of the opening with its blue arrow (forward)
// pointing outside. If the player pushes into the opening, they are slid back.
// The same script guards the castle gate, whose bars have gaps the player could
// squeeze through. There it switches off when the gate opens.

using UnityEngine;

public class WindowBlocker : MonoBehaviour
{
    public float halfWidth = 0.75f;     // half the width of the opening
    public float keepBack = 0.6f;       // how far back from the opening the player must stay
    public GateController gate;         // only filled in on the castle gate: stop blocking once it opens

    private Transform player;
    private CharacterController controller;

    void Start()
    {
        player = FindFirstObjectByType<PlayerMovement>().transform;
        controller = player.GetComponent<CharacterController>();
    }

    void Update()
    {
        // On the castle gate: once the puzzle opens it, let the player through.
        if (gate != null && gate.IsOpen())
        {
            return;
        }

        Vector3 offset = player.position - transform.position;

        // How far the player is to the side of the opening, and how far through it.
        // depth is negative on the player's side and positive on the far side.
        float side = Vector3.Dot(offset, transform.right);
        float depth = Vector3.Dot(offset, transform.forward);

        bool inFrontOfOpening = Mathf.Abs(side) < halfWidth;
        bool pushingThrough = depth > -keepBack && depth < 0.3f;

        if (inFrontOfOpening && pushingThrough)
        {
            // Slide the player back to the allowed distance.
            controller.Move(-transform.forward * (depth + keepBack));
        }
    }
}
