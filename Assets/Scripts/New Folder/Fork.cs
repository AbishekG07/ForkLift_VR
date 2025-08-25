using System.Threading;
using UnityEngine;

public class Fork : MonoBehaviour
{
    public float movementSpeed = 3f;
    private Lifter carrier;

    void Start()
    {
        carrier = GetComponentInParent<Lifter>();

        if (carrier == null)
        {
            Debug.LogError("CarriedObject must be a child of a GameObject with the Carrier script!");
        }
    }

    void Update()
    {
        if (carrier == null) return;

        // Get input
        float verticalInput = 0f;
        if (Input.GetKey(KeyCode.UpArrow)) verticalInput = 1f;
        if (Input.GetKey(KeyCode.DownArrow)) verticalInput = -1f;

        // Calculate new position
        float newY = transform.localPosition.y + verticalInput * movementSpeed * Time.deltaTime;

        // Clamp the position between min and max
        newY = Mathf.Clamp(newY, carrier.minY, carrier.maxY);

        // Apply the new position
        transform.localPosition = new Vector3(
            transform.localPosition.x,
            newY,
            transform.localPosition.z
        );
    }

}
