using UnityEngine;

public class DayNightCycle : MonoBehaviour
{
    [Header("Day-Night Cycle Settings")]
    [Tooltip("Time (in real seconds) for a full 360° day cycle.")]
    public float secondsPerDay = 120f; // Default: 2 minutes for a full day

    [Tooltip("Set to true if you want the cycle to start at a random rotation.")]
    public bool randomStartRotation = false;

    private void Start()
    {
        if (randomStartRotation)
        {
            float randomYRotation = Random.Range(0f, 360f);
            transform.rotation = Quaternion.Euler(randomYRotation, 0f, 0f);
        }
    }

    private void Update()
    {
        if (secondsPerDay <= 0f) return;

        // Calculate degrees per second (360° in full day)
        float rotationSpeed = 360f / secondsPerDay;

        // Rotate around X axis (like the sun rising and setting)
        transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
    }
}
