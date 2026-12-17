using UnityEngine;

public class MARS_RobotRotation : MonoBehaviour
{
    [Header("Параметры вращения")]
    public float rotationAngle = 15f;
    public float rotationSpeed = 0.8f;

    private Quaternion startRotation;

    void Start()
    {
        startRotation = transform.localRotation;
    }

    void Update()
    {
        float angle =
            Mathf.Sin(Time.time * rotationSpeed) * rotationAngle;

        transform.localRotation =
            startRotation * Quaternion.Euler(0f, angle, 0f);
    }
}