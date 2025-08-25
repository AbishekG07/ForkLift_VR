using UnityEngine;

public class BodyMovement : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float rotationSpeed = 120f;

    void Update()
    {
        // Get movement input
        float horizontal = 0f;
        float vertical = 0f;

        if (Input.GetKey(KeyCode.A)) vertical += 1f;
        if (Input.GetKey(KeyCode.D)) vertical -= 1f;
        if (Input.GetKey(KeyCode.W)) horizontal -= 1f;
        if (Input.GetKey(KeyCode.S)) horizontal += 1f;

        // Normalize diagonal movement
        Vector3 movement = new Vector3(horizontal, 0, vertical).normalized;

        // Apply movement
        transform.Translate(movement * moveSpeed * Time.deltaTime, Space.World);

        // Rotate toward movement direction if moving
        if (movement.magnitude > 0.1f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(movement);
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}
