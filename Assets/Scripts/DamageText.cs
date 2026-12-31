using UnityEngine;
using TMPro;
using System;

public class DamageText : MonoBehaviour
{
    private TMP_Text textMesh;
    private Action<DamageText> onReturnToPool;

    private float elapsed;
    private float duration = 0.4f;
    private float moveSpeed = 2.5f;
    private Color originColor;

    private void Awake()
    {
        textMesh = GetComponent<TMP_Text>();
        originColor = textMesh.color;
    }

    public void Setup(Vector3 worldPos, int damage, Action<DamageText> returnAction)
    {
        transform.position = worldPos + new Vector3(0f, 0.5f, 0f);
        textMesh.text = damage.ToString();
        onReturnToPool = returnAction;

        elapsed = 0f;
        textMesh.color = originColor;
    }

    private void Update()
    {
        elapsed += Time.deltaTime;
        transform.position += Vector3.up * (moveSpeed * Time.deltaTime);

        float alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
        textMesh.color = new Color(originColor.r, originColor.g, originColor.b, alpha);

        if (elapsed >= duration)
        {
            onReturnToPool?.Invoke(this);
        }
    }
}
