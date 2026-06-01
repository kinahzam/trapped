using UnityEngine;

public class DiamondSpin : MonoBehaviour
{
    [Header("Spin Settings")]
    public float rotateSpeed = 90f;

    [Header("Float Settings")]
    public float floatSpeed = 2f;
    public float floatHeight = 0.25f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        // Spin
        transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime, Space.World);

        // Floating up & down
        float newY = startPos.y + Mathf.Sin(Time.time * floatSpeed) * floatHeight;
        transform.position = new Vector3(transform.position.x, newY, transform.position.z);
    }
}
