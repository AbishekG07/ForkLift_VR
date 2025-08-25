using UnityEngine;

public class Lifter : MonoBehaviour
{
    public float minY = -2f;
    public float maxY = 2f;
    public float movementSpeed = 3f;

    // Visual indicators for the min/max positions
    public GameObject minIndicator;
    public GameObject maxIndicator;

    void Start()
    {
        CreateIndicators();
    }

    void CreateIndicators()
    {
        // Create min position indicator
        if (minIndicator == null)
        {
            minIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
            minIndicator.transform.SetParent(transform);
            minIndicator.transform.localScale = new Vector3(1f, 0.1f, 1f);
            minIndicator.transform.localPosition = new Vector3(0, minY, 0);
            minIndicator.GetComponent<Renderer>().material.color = Color.red;
            minIndicator.name = "MinPosition";
        }

        // Create max position indicator
        if (maxIndicator == null)
        {
            maxIndicator = GameObject.CreatePrimitive(PrimitiveType.Cube);
            maxIndicator.transform.SetParent(transform);
            maxIndicator.transform.localScale = new Vector3(1f, 0.1f, 1f);
            maxIndicator.transform.localPosition = new Vector3(0, maxY, 0);
            maxIndicator.GetComponent<Renderer>().material.color = Color.green;
            maxIndicator.name = "MaxPosition";
        }
    }

    void OnValidate()
    {
        // Update indicator positions when values change in the inspector
        if (minIndicator != null)
            minIndicator.transform.localPosition = new Vector3(0, minY, 0);

        if (maxIndicator != null)
            maxIndicator.transform.localPosition = new Vector3(0, maxY, 0);
    }
}
