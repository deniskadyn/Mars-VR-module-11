using UnityEngine;
using System.Collections;

public class MARS_BlueSunAnimation : MonoBehaviour
{
    public float riseHeight = 6f;
    public float riseDuration = 8f;

    private Vector3 targetPosition;

    void Start()
    {
        targetPosition = transform.position;

        transform.position = targetPosition - Vector3.up * riseHeight;

        StartCoroutine(Sunrise());
    }

    private IEnumerator Sunrise()
    {
        float elapsed = 0f;
        Vector3 startPosition = transform.position;

        while (elapsed < riseDuration)
        {
            elapsed += Time.deltaTime;

            float progress = Mathf.Clamp01(elapsed / riseDuration);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                progress
            );

            yield return null;
        }

        transform.position = targetPosition;
    }
}