using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;
    [SerializeField] private float moveSpeed = 2f;
    [SerializeField] private bool movementEnabled = true;

    private bool movingToB = true;

    private void Start()
    {
        if (moveSpeed <= 0f) moveSpeed = 0.1f;
        if (pointA != null) transform.position = pointA.position;
    }

    private void Update()
    {
        if (!movementEnabled || pointA == null || pointB == null) return;

        Vector3 target;
        if (movingToB)
        {
            target = pointB.position;
        }
        else
        {
            target = pointA.position;
        }

        transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.01f)
        {
            movingToB = !movingToB;
        }
    }
}