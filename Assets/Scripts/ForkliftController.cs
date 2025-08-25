using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ForkliftLiftController : MonoBehaviour
{
    // ... [other variables]

    [Header("XR Controller")]
    [Tooltip("If not assigned, will try to find it automatically")]
    public XRController rightHandController;

    void Start()
    {
        // Initialize the fork at the minimum height
        //currentHeight = minHeight;
        //UpdateForkPosition();

        // Try to find the right controller if not assigned
        if (rightHandController == null)
        {
            FindRightController();
        }
    }

    private void FindRightController()
    {
        // Find all XR controllers in the scene
        var controllers = FindObjectsOfType<XRBaseController>();

        foreach (var controller in controllers)
        {
            // Check if this is the right-hand controller
            if (controller.gameObject.name.ToLower().Contains("right") && controller is XRController xrController)
            {
                rightHandController = xrController;
                Debug.Log("Found right controller: " + controller.gameObject.name);
                break;
            }
        }

        if (rightHandController == null && controllers.Length > 0)
        {
            // Fallback: just use the first controller found if it's an XRController
            if (controllers[0] is XRController fallbackController)
            {
                rightHandController = fallbackController;
                Debug.LogWarning("Using first controller found as fallback: " +
                                rightHandController.gameObject.name);
            }
        }

        if (rightHandController == null)
        {
            Debug.LogError("No suitable XRController found in the scene!");
        }
    }

    // ... [rest of the code]
}