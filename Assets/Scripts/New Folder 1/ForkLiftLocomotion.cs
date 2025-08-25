using UnityEngine;
using UnityEngine.InputSystem;

public class ForkLiftLocomotion : MonoBehaviour
{
    [Header("Movement Settings")]
    public float maxSpeed = 5f;
    public float acceleration = 2f;
    public float deceleration = 4f;
    public float rotationSpeed = 60f;

    [Header("XR Controller Input")]
    public InputActionReference rightTriggerAction;
    public InputActionReference leftTriggerAction;
    public InputActionReference leftThumbstickAction;

    private float currentSpeed = 0f;
    private Rigidbody forkliftRigidbody;
    private bool isGrounded = true;

    void Start()
    {
        // Get or add Rigidbody component
        forkliftRigidbody = GetComponent<Rigidbody>();
        if (forkliftRigidbody == null)
        {
            forkliftRigidbody = gameObject.AddComponent<Rigidbody>();
            forkliftRigidbody.mass = 1000f; // Heavy like a real forklift
            forkliftRigidbody.linearDamping = 0.5f; // Air resistance
            forkliftRigidbody.angularDamping = 2f; // Rotational resistance
        }

        // Enable input actions
        if (rightTriggerAction != null) rightTriggerAction.action.Enable();
        if (leftTriggerAction != null) leftTriggerAction.action.Enable();
        if (leftThumbstickAction != null) leftThumbstickAction.action.Enable();
    }

    void Update()
    {
        HandleMovementInput();
    }

    void FixedUpdate()
    {
        ApplyMovement();
        ApplyRotation();
        CheckGrounded();
    }

    private void HandleMovementInput()
    {
        float rightTriggerValue = 0f;
        float leftTriggerValue = 0f;

        // Get trigger values
        if (rightTriggerAction != null)
            rightTriggerValue = rightTriggerAction.action.ReadValue<float>();

        if (leftTriggerAction != null)
            leftTriggerValue = leftTriggerAction.action.ReadValue<float>();

        // Calculate target speed based on triggers
        float targetSpeed = 0f;

        if (rightTriggerValue > 0.1f)
        {
            targetSpeed = rightTriggerValue * maxSpeed; // Forward
        }
        else if (leftTriggerValue > 0.1f)
        {
            targetSpeed = -leftTriggerValue * maxSpeed; // Backward
        }

        // Smoothly adjust current speed toward target speed
        if (Mathf.Abs(targetSpeed) > 0.1f)
        {
            currentSpeed = Mathf.Lerp(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
        }
        else
        {
            // Decelerate when no input
            currentSpeed = Mathf.Lerp(currentSpeed, 0f, deceleration * Time.deltaTime);
        }

        // Clamp speed to prevent overshooting
        currentSpeed = Mathf.Clamp(currentSpeed, -maxSpeed, maxSpeed);
    }

    private void ApplyMovement()
    {
        if (!isGrounded) return;

        // Calculate movement direction (forward relative to the forklift)
        Vector3 movement = transform.forward * currentSpeed * Time.fixedDeltaTime;

        // Apply movement to the rigidbody
        forkliftRigidbody.MovePosition(forkliftRigidbody.position + movement);
    }

    private void ApplyRotation()
    {
        if (!isGrounded || Mathf.Abs(currentSpeed) < 0.1f) return;

        // Get thumbstick input for steering
        Vector2 thumbstickInput = Vector2.zero;
        if (leftThumbstickAction != null)
            thumbstickInput = leftThumbstickAction.action.ReadValue<Vector2>();

        // Only use horizontal (X) input for steering
        float steerInput = thumbstickInput.x;

        if (Mathf.Abs(steerInput) > 0.1f)
        {
            // Calculate rotation amount based on speed and input
            float rotationAmount = steerInput * rotationSpeed * Time.fixedDeltaTime;

            // Adjust rotation based on direction of travel
            if (currentSpeed < 0) rotationAmount *= -1; // Reverse steering when going backward

            // Apply rotation
            Quaternion deltaRotation = Quaternion.Euler(0f, rotationAmount, 0f);
            forkliftRigidbody.MoveRotation(forkliftRigidbody.rotation * deltaRotation);
        }
    }

    private void CheckGrounded()
    {
        // Simple ground check - you might want to improve this
        RaycastHit hit;
        isGrounded = Physics.Raycast(transform.position, -Vector3.up, out hit, 0.2f);
    }

    public float GetCurrentSpeed()
    {
        return currentSpeed;
    }

    public bool IsGrounded()
    {
        return isGrounded;
    }

    void OnDisable()
    {
        // Disable input actions when script is disabled
        if (rightTriggerAction != null) rightTriggerAction.action.Disable();
        if (leftTriggerAction != null) leftTriggerAction.action.Disable();
        if (leftThumbstickAction != null) leftThumbstickAction.action.Disable();
    }
}
