using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    public static CameraShake Instance { get; private set; }

    private Vector3 originLocalPos;
    private Coroutine shakeCoroutine;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        originLocalPos = transform.localPosition;
    }

    public void Shake(float duration = 0.15f, float magnitude = 0.15f)
    {
        if (shakeCoroutine != null)
        {
            StopCoroutine(shakeCoroutine);
            transform.localPosition = originLocalPos;
        }
        shakeCoroutine = StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (Time.timeScale > 0f)
            {
                elapsed += Time.deltaTime;
                float damper = 1f - (elapsed / duration);
                Vector2 offset = Random.insideUnitCircle * (magnitude * damper);
                transform.localPosition = originLocalPos + new Vector3(offset.x, offset.y, 0f);
            }
            yield return null;
        }

        transform.localPosition = originLocalPos;
        shakeCoroutine = null;
    }
}
