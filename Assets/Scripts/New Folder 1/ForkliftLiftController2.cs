using UnityEngine;
using UnityEngine.InputSystem;

public class ForkliftLiftController2 : MonoBehaviour
{
    [Header("Lifter Component")]
    public Transform lifterTransform; // Only the lifter will move

    [Header("Lift Settings")]
    public float minHeight = 0f;
    public float maxHeight = 2f;
    public float liftSpeed = 1f;

    [Header("XR Input")]
    public InputActionReference rightThumbstickInput;

    private float currentHeight;
    private Vector3 initialLifterPosition;

    void Start()
    {
        // Store initial position
        if (lifterTransform != null)
        {
            initialLifterPosition = lifterTransform.localPosition;
        }

        // Initialize height
        currentHeight = minHeight;
        UpdateLiftPosition();

        // Enable input action
        if (rightThumbstickInput != null)
        {
            rightThumbstickInput.action.Enable();
        }
    }

    void Update()
    {
        HandleLiftInput();
    }

    private void HandleLiftInput()
    {
        if (rightThumbstickInput == null || lifterTransform == null) return;

        // Get thumbstick input
        Vector2 input = rightThumbstickInput.action.ReadValue<Vector2>();

        // Use vertical axis for lift control
        float liftInput = input.y;

        // Apply deadzone to prevent drifting
        if (Mathf.Abs(liftInput) > 0.1f)
        {
            // Calculate new height
            currentHeight += liftInput * liftSpeed * Time.deltaTime;

            // Clamp height between min and max
            currentHeight = Mathf.Clamp(currentHeight, minHeight, maxHeight);

            // Update the lift position
            UpdateLiftPosition();
        }
    }

    private void UpdateLiftPosition()
    {
        // Move only the lifter vertically based on its initial position
        Vector3 newPosition = initialLifterPosition;
        newPosition.y = initialLifterPosition.y + currentHeight;
        lifterTransform.localPosition = newPosition;
    }

    // For debugging
    public float GetCurrentHeight()
    {
        return currentHeight;
    }

    void OnDisable()
    {
        if (rightThumbstickInput != null)
        {
            rightThumbstickInput.action.Disable();
        }
    }
}
