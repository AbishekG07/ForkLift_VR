using UnityEngine;
using UnityEngine.InputSystem;

public class ForkliftRealDrive : MonoBehaviour
{
    [Header("Wheel Colliders (Physics)")]
    public WheelCollider FL, FR, RL, RR;

    [Header("Wheel Visuals (Transforms)")]
    public Transform FL_Vis, FR_Vis, RL_Vis, RR_Vis;

    [Header("XR Input (drag from XRI Default Input Actions)")]
    public InputActionProperty moveAction;   // Left joystick
    public InputActionProperty brakeAction;  // Optional brake

    [Header("Vehicle")]
    public Rigidbody rb;
    public Transform centerOfMass;

    public float maxSpeed = 6f;
    public float maxMotorTorque = 1800f;
    public float maxBrakeTorque = 4000f;
    public float maxSteerAngleLowSpeed = 55f;
    public float maxSteerAngleHighSpeed = 15f;
    public float speedForSteerLerp = 4f;

    [Header("Stability")]
    public float antiRollFront = 9000f;
    public float antiRollRear = 7000f;

    [Header("Keyboard Fallback")]
    public bool enableKeyboard = true;

    void Awake()
    {
        if (!rb) rb = GetComponent<Rigidbody>();
        if (centerOfMass) rb.centerOfMass = transform.InverseTransformPoint(centerOfMass.position);

        // Correct Rigidbody settings
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
        rb.linearDamping = 0.05f;       // replaces linearDamping
        rb.angularDamping = 0.5f; // replaces angularDamping
        rb.mass = Mathf.Max(rb.mass, 1000f);
    }

    void OnEnable()
    {
        moveAction.action?.Enable();
        brakeAction.action?.Enable();
    }
    void OnDisable()
    {
        moveAction.action?.Disable();
        brakeAction.action?.Disable();
    }

    void FixedUpdate()
    {
        // --- 1) Input ---
        Vector2 mv = enableKeyboard ? new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")) : Vector2.zero;
        bool brake = enableKeyboard && Input.GetKey(KeyCode.Space);

        if (moveAction.action != null && moveAction.action.enabled)
            mv = moveAction.action.ReadValue<Vector2>();

        if (brakeAction.action != null && brakeAction.action.enabled)
            brake = brakeAction.action.IsPressed();

        float steerInput = Mathf.Clamp(mv.x, -1f, 1f);
        float throttleInput = Mathf.Clamp(mv.y, -1f, 1f);

        // --- 2) Speed & steering ---
        float speed = rb.linearVelocity.magnitude;

        float steerAngle = Mathf.Lerp(
            maxSteerAngleLowSpeed,
            maxSteerAngleHighSpeed,
            Mathf.Clamp01(speed / speedForSteerLerp)
        ) * steerInput;

        RL.steerAngle = steerAngle;
        RR.steerAngle = steerAngle;

        // --- 3) Motor ---
        float speedFactor = Mathf.Clamp01(1f - (speed / maxSpeed));
        float motor = throttleInput * maxMotorTorque * speedFactor;

        FL.motorTorque = motor;
        FR.motorTorque = motor;

        // --- 4) Brake ---
        float brakeTorque = brake ? maxBrakeTorque : 0f;
        FL.brakeTorque = brakeTorque;
        FR.brakeTorque = brakeTorque;
        RL.brakeTorque = brakeTorque;
        RR.brakeTorque = brakeTorque;

        // --- 5) Stability ---
        ApplyAntiRoll(FL, FR, antiRollFront);
        ApplyAntiRoll(RL, RR, antiRollRear);

        // --- 6) Visuals ---
        UpdateWheelVisual(FL, FL_Vis);
        UpdateWheelVisual(FR, FR_Vis);
        UpdateWheelVisual(RL, RL_Vis);
        UpdateWheelVisual(RR, RR_Vis);
    }

    void ApplyAntiRoll(WheelCollider left, WheelCollider right, float antiRoll)
    {
        bool groundedL = left.GetGroundHit(out WheelHit hitL);
        bool groundedR = right.GetGroundHit(out WheelHit hitR);

        float travelL = groundedL ? (-left.transform.InverseTransformPoint(hitL.point).y - left.radius) / left.suspensionDistance : 1f;
        float travelR = groundedR ? (-right.transform.InverseTransformPoint(hitR.point).y - right.radius) / right.suspensionDistance : 1f;

        float antiRollForce = (travelL - travelR) * antiRoll;
        if (groundedL)
            rb.AddForceAtPosition(left.transform.up * -antiRollForce, left.transform.position);
        if (groundedR)
            rb.AddForceAtPosition(right.transform.up * antiRollForce, right.transform.position);
    }

    void UpdateWheelVisual(WheelCollider col, Transform vis)
    {
        if (!vis) return;
        col.GetWorldPose(out Vector3 pos, out Quaternion rot);
        vis.SetPositionAndRotation(pos, rot); // adjust if orientation looks wrong
    }
}
