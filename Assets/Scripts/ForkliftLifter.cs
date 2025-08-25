using UnityEngine;
using UnityEngine.InputSystem;

public class ForkliftLifter : MonoBehaviour
{
    [Header("References")]
    public Transform fork;         // The fork mesh that moves up/down
    public Transform minPoint;     // Empty GameObject at the lowest position
    public Transform maxPoint;     // Empty GameObject at the highest position

    [Header("Lift Settings")]
    public float liftSpeed = 2f;   // Speed of lifting

    [Header("Input Action")]
    public InputActionProperty liftAction;  // Drag & drop LiftFork action here

    private float t = 0f; // normalized position between min and max (0 = min, 1 = max)

    void Update()
    {
        float input = liftAction.action.ReadValue<float>();

        // Debug check
        Debug.Log("Lift input: " + input);

        if (input != 0 && fork != null && minPoint != null && maxPoint != null)
        {
            Vector3 newPos = fork.position + Vector3.up * input * Time.deltaTime;
            newPos.y = Mathf.Clamp(newPos.y, minPoint.position.y, maxPoint.position.y);
            fork.position = newPos;
        }
    }
}
