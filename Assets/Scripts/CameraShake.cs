using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Coroutine shakeCoroutine;
    private Vector3 originalPosition;

    void Awake()
    {
        originalPosition = transform.localPosition;
    }

    public void Shake(float intensity, float duration)
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        transform.localPosition = originalPosition;

        shakeCoroutine = StartCoroutine(
            ShakeRoutine(intensity, duration));
    }

    IEnumerator ShakeRoutine(float intensity, float duration)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float strength = intensity *
                (1f - elapsed / duration);

            transform.localPosition =
                originalPosition +
                Random.insideUnitSphere * strength;

            elapsed += Time.deltaTime;

            yield return null;
        }

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }

    void OnDisable()
    {
        if (shakeCoroutine != null)
            StopCoroutine(shakeCoroutine);

        transform.localPosition = originalPosition;
        shakeCoroutine = null;
    }
}