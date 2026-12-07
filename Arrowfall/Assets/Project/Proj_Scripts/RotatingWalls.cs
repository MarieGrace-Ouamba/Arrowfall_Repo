using UnityEngine;

public class RotatingWalls : MonoBehaviour
{
    public float turnSpeed = 45f;       // degrees per second

    private float targetAngle = 0f;     // the angle the walls are turning toward
    private float currentAngle = 0f;

    void Update()
    {
        // Move the current angle a little closer to the target every frame
        currentAngle = Mathf.MoveTowards(currentAngle, targetAngle, turnSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0, currentAngle, 0);
    }

    // The lever calls this
    public void Turn()
    {
        if (!IsTurning())
        {
            targetAngle = targetAngle + 90f;
        }
    }

    public bool IsTurning()
    {
        return currentAngle != targetAngle;
    }
}