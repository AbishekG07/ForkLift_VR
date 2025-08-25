using UnityEngine;

public class VehicleController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float maxSpeed = 10f;
    public float acceleration = 5f;
    public float reverseSpeed = 5f;
    public float brakeForce = 10f;

    [Header("Steering Settings")]
    public float maxSteerAngle = 75f;
    public float steerSpeed = 2f;

    [Header("Current State")]
    public float currentSpeed;
    public float currentSteerAngle;

    private Rigidbody rb;
    private float targetSteerAngle;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.mass = 1000f;
            rb.linearDamping = 0.1f;
            rb.angularDamping = 2f;
        }
    }

    void Update()
    {
        HandleInput();
        UpdateSteering();
    }

    void FixedUpdate()
    {
        ApplyMovement();
        ApplySteering();
    }

    void HandleInput()
    {
        // Forward/Backward input
        if (Input.GetKey(KeyCode.W))
        {
            currentSpeed = Mathf.Lerp(currentSpeed, maxSpeed, acceleration * Time.deltaTime);
        }
        else if (Input.GetKey(KeyCode.S))
        {
            // Brake or reverse based on current direction
            if (currentSpeed > 0)
            {
                currentSpeed = Mathf.Lerp(currentSpeed, 0, brakeForce * Time.deltaTime);
            }
            else
            {
                currentSpeed = Mathf.Lerp(currentSpeed, -reverseSpeed, acceleration * Time.deltaTime);
            }
        }
        else
        {
            // Gradually slow down when no input
            currentSpeed = Mathf.Lerp(currentSpeed, 0, brakeForce * Time.deltaTime);
        }

        // Steering input
        if (Input.GetKey(KeyCode.A))
        {
            targetSteerAngle = -maxSteerAngle;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            targetSteerAngle = maxSteerAngle;
        }
        else
        {
            targetSteerAngle = 0f;
        }
    }

    void UpdateSteering()
    {
        // Smoothly interpolate to target steer angle
        currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetSteerAngle, steerSpeed * Time.deltaTime);
    }

    void ApplyMovement()
    {
        // Only move forward/backward (in local Z direction)
        Vector3 movement = transform.forward * currentSpeed * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + movement);
    }

    void ApplySteering()
    {
        // Only rotate around Y axis
        Quaternion steerRotation = Quaternion.Euler(0, currentSteerAngle * Time.fixedDeltaTime, 0);
        rb.MoveRotation(rb.rotation * steerRotation);
    }

    // Visualize steering angle in editor
    void OnDrawGizmos()
    {
        // Draw steering direction
        float arrowLength = 2f;
        Vector3 direction = Quaternion.Euler(0, currentSteerAngle, 0) * transform.forward;
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, direction * arrowLength);

        // Draw current velocity
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, transform.forward * currentSpeed * 0.3f);
    }
}
