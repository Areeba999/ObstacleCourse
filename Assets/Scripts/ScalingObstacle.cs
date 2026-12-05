using UnityEngine;

public class ScalingObstacle : MonoBehaviour
{
    [SerializeField] private float minScale = 1f;
    [SerializeField] private float maxScale = 5f;
    [SerializeField] private float scaleSpeed = 1f;
    [SerializeField] private bool animationEnabled = true;

    private bool isGrowing = true;

    private void Start()
    {
        if (minScale <= 0f) minScale = 0.1f;
        if (maxScale <= minScale) maxScale = minScale + 1f;
        if (scaleSpeed <= 0f) scaleSpeed = 0.1f;

        float start = Mathf.Clamp(transform.localScale.x, minScale, maxScale);
        transform.localScale = Vector3.one * start;
    }

    private void Update()
    {
        if (!animationEnabled) return;

        float current = transform.localScale.x;

        if (isGrowing)
        {
            current += scaleSpeed * Time.deltaTime;
            if (current >= maxScale)
            {
                current = maxScale;
                isGrowing = false;
            }
        }
        else
        {
            current -= scaleSpeed * Time.deltaTime;
            if (current <= minScale)
            {
                current = minScale;
                isGrowing = true;
            }
        }

        transform.localScale = Vector3.one * current;
    }
}