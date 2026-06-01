using UnityEngine;

public class SwingingBlade : MonoBehaviour
{
    [Header("Swing Settings")]
    [SerializeField] private float swingAngle = 60f;   // sudut maksimum
    [SerializeField] private float swingSpeed = 2f;    // kelajuan ayunan

    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.localRotation;
    }

    void Update()
    {
        float angle = Mathf.Sin(Time.time * swingSpeed) * swingAngle;
        transform.localRotation = startRotation * Quaternion.Euler(0f, 0f, angle);
    }
}
