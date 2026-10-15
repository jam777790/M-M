using UnityEngine;
using System;

[RequireComponent(typeof(Collider2D))]
public class ExpGem : MonoBehaviour
{
    [Header("보석 등급별 스프라이트 (선택사항)")]
    public Sprite greenSprite; // 소형 (1~5)
    public Sprite blueSprite;  // 중형 (6~30)
    public Sprite redSprite;   // 대형 (31 이상)

    private SpriteRenderer spriteRenderer;
    private int expAmount;
    private Action<ExpGem> onReturnToPool; // 풀 반환 콜백

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // 스포너에서 보석을 바닥에 생성할 때 호출하는 초기화 함수
    public void SpawnSetup(Vector2 spawnPos, int expValue, Action<ExpGem> returnAction)
    {
        transform.position = spawnPos;
        expAmount = expValue;
        onReturnToPool = returnAction;

        UpdateGemVisual(expAmount);
    }

    // 기획서 기준: 경험치 수치에 따라 보석 등급(시각 효과) 변경
    private void UpdateGemVisual(int exp)
    {
        if (spriteRenderer == null) return;

        if (exp >= 31)
        {
            if (redSprite != null) spriteRenderer.sprite = redSprite;
            else spriteRenderer.color = Color.red; // 스프라이트 미연결 시 색상으로 구분
        }
        else if (exp >= 6)
        {
            if (blueSprite != null) spriteRenderer.sprite = blueSprite;
            else spriteRenderer.color = Color.cyan;
        }
        else
        {
            if (greenSprite != null) spriteRenderer.sprite = greenSprite;
            else spriteRenderer.color = Color.green;
        }
    }

    // 4주차 임시 획득 판정: 플레이어가 보석 위를 지나가면 획득 (5주차에 자석 흡수 및 레벨업 연동)
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log($"[경험치 보석 획득!] +{expAmount} EXP");

            // TODO (5주차): 플레이어 경험치 매니저에 expAmount 가산

            // 파괴(Destroy) 대신 풀로 반환
            onReturnToPool?.Invoke(this);
        }
    }
}