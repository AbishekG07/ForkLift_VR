using UnityEngine;
using UnityEngine.InputSystem;

public class ForkLiftMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float turnSpeed = 60f;
    public float acceleration = 2f;
    public float deceleration = 4f;

    [Header("XR Input")]
    public InputActionProperty leftStickAction;

    [Header("Keyboard Controls (Testing)")]
    public bool enableKeyboardControls = true;
    public float keyboardMoveSpeed = 5f;
    public float keyboardTurnSpeed = 90f;

    [Header("Debug Options")]
    public bool showDebugInfo = true;
    public bool logInputValues = false;

    private Rigidbody rb;
    private Vector2 inputAxis;
    private float currentSpeed = 0f;
    private bool usingKeyboard = false;

    void Start()
    {
        // Get the Rigidbody component
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("ForkliftMovement requires a Rigidbody component!");
            if (showDebugInfo) Debug.Log("Adding Rigidbody component...");
            rb = gameObject.AddComponent<Rigidbody>();
        }

        // Set up Rigidbody properties
        rb.mass = 1000f;
        rb.linearDamping = 0.5f;
        rb.angularDamping = 0.5f;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;

        // Freeze rotation on X and Z to prevent tipping
        rb.constraints = RigidbodyConstraints.FreezeRotationX | RigidbodyConstraints.FreezeRotationZ;

        // Enable input action
        if (leftStickAction.action != null)
        {
            leftStickAction.action.Enable();
            if (showDebugInfo) Debug.Log("Left stick action enabled");
        }
        else
        {
            Debug.LogError("Left Stick Action is not assigned!");
        }

        if (showDebugInfo)
        {
            Debug.Log("Keyboard controls: " + (enableKeyboardControls ? "Enabled" : "Disabled"));
            Debug.Log("Use WASD keys for movement if VR controllers aren't available");
        }
    }

    void Update()
    {
        // Check which input method to use
        CheckInputMethod();

        // Read input based on the active method
        if (usingKeyboard)
        {
            ReadKeyboardInput();
        }
        else
        {
            ReadVRInput();
        }

        // Handle movement logic
        HandleMovement();

        // Log input values if enabled
        if (logInputValues && showDebugInfo)
        {
            Debug.Log($"Input Axis: X={inputAxis.x}, Y={inputAxis.y}");
        }
    }

    void FixedUpdate()
    {
        // Apply movement in FixedUpdate for physics-based movement
        ApplyMovement();
    }

    private void CheckInputMethod()
    {
        // Check if we should switch to keyboard controls
        if (enableKeyboardControls && (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D)))
        {
            usingKeyboard = true;
            if (showDebugInfo && logInputValues) Debug.Log("Using keyboard controls");
        }
        // Check if we should switch back to VR controls
        else if (leftStickAction.action != null && leftStickAction.action.ReadValue<Vector2>().magnitude > 0.1f)
        {
            usingKeyboard = false;
            if (showDebugInfo && logInputValues) Debug.Log("Using VR controls");
        }
    }

    private void ReadVRInput()
    {
        // Read input from the left thumbstick
        if (leftStickAction.action != null)
        {
            inputAxis = leftStickAction.action.ReadValue<Vector2>();
        }
        else
        {
            inputAxis = Vector2.zero;
            if (showDebugInfo) Debug.LogWarning("Left Stick Action is null!");
        }
    }

    private void ReadKeyboardInput()
    {
        // Reset input axis
        inputAxis = Vector2.zero;

        // Forward/Backward movement (W/S keys)
        if (Input.GetKey(KeyCode.W))
        {
            inputAxis.y = 1f;
        }
        else if (Input.GetKey(KeyCode.S))
        {
            inputAxis.y = -1f;
        }

        // Rotation (A/D keys)
        if (Input.GetKey(KeyCode.A))
        {
            inputAxis.x = -1f;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            inputAxis.x = 1f;
        }
    }

    private void HandleMovement()
    {
        // Use appropriate speed based on input method
        float speed = usingKeyboard ? keyboardMoveSpeed : moveSpeed;

        // Calculate target speed based on forward/backward input
        float targetSpeed = inputAxis.y * speed;

        // Accelerate or decelerate toward target speed
        if (Mathf.Abs(targetSpeed) > 0.1f)
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, targetSpeed, acceleration * Time.deltaTime);
        }
        else
        {
            currentSpeed = Mathf.MoveTowards(currentSpeed, 0f, deceleration * Time.deltaTime);
        }

        if (showDebugInfo && logInputValues)
        {
            Debug.Log($"Target Speed: {targetSpeed}, Current Speed: {currentSpeed}");
        }
    }

    private void ApplyMovement()
    {
        // Use appropriate turn speed based on input method
        float turnSpeedToUse = usingKeyboard ? keyboardTurnSpeed : turnSpeed;

        // Only apply movement if we have significant input
        if (Mathf.Abs(currentSpeed) > 0.01f)
        {
            // Move forward/backward
            Vector3 movement = transform.right * currentSpeed * Time.fixedDeltaTime;
            rb.MovePosition(rb.position + movement);

            if (showDebugInfo && logInputValues) Debug.Log($"Applying movement: {movement}");
        }

        // Handle rotation if we have horizontal input
        if (Mathf.Abs(inputAxis.x) > 0.1f)
        {
            float turn = inputAxis.x * turnSpeedToUse * Time.fixedDeltaTime;
            Quaternion turnRotation = Quaternion.Euler(0f, turn, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);

            if (showDebugInfo && logInputValues) Debug.Log($"Applying rotation: {turn} degrees");
        }
    }

    void OnEnable()
    {
        if (leftStickAction.action != null)
        {
            leftStickAction.action.Enable();
        }
    }

    void OnDisable()
    {
        if (leftStickAction.action != null)
        {
            leftStickAction.action.Disable();
        }
    }

    // Method to manually test movement without VR controllers
    public void TestMovement(Vector2 testInput)
    {
        inputAxis = testInput;
        HandleMovement();
        ApplyMovement();
    }

    // Draw debug gizmos to show movement direction
    void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;

        // Draw forward direction
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * 2f);

        // Draw movement direction
        if (inputAxis.magnitude > 0.1f)
        {
            Gizmos.color = Color.green;
            Vector3 moveDir = (transform.forward * inputAxis.y + transform.right * inputAxis.x).normalized;
            Gizmos.DrawRay(transform.position, moveDir * 3f);
        }
    }
}
