using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationSpeed = 90f;
    [SerializeField] private bool rotationEnabled = true;

    private void Update()
    {
        if (!rotationEnabled) return;
        if (rotationAxis == Vector3.zero) return;
        if (rotationSpeed <= 0f) return;

        transform.Rotate(rotationAxis.normalized, rotationSpeed * Time.deltaTime, Space.Self);
    }
}