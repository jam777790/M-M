using System.Collections;
using System.Threading;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public float maxHp = 100f;
    private float currentHp;

    // 무적 상태를 체크하는 플래그 (콜라이더는 끄지 않음!)
    private bool isInvincible = false;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentHp = maxHp;
    }

    // 몬스터와 계속 닿아있는 동안(Stay) 체크하여 다단 히트를 허용하되 무적으로 방어함
    private void OnTriggerStay2D(Collider2D collision)
    {
        // 충돌한 상대가 몬스터인지 확인
        if (collision.gameObject.layer == LayerMask.NameToLayer("Monster") && !isInvincible)
        {
            // 내 몸체가 아닌 자석 콜라이더로 들어온 충돌 이벤트라면 데미지 무시
            if (collision.Distance(GetComponent<Collider2D>()).distance > 0.05f) return;

            Monster attacker = collision.GetComponent<Monster>();
            if (attacker != null)
            {
                TakeDamage(attacker.monsterData.contactDamage);
            }
        }
    }

    private void TakeDamage(float damage)
    {
        currentHp -= damage;
        Debug.Log($"플레이어 피격! 남은 체력: {currentHp}");

        if (currentHp <= 0)
        {
            Debug.Log("게임 오버!");
        }
        else
        {
            // 무적 시간 및 깜빡임 연출 실행
            StartCoroutine(InvincibilityRoutine());
        }
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true; // 무적 상태 켜기

        // 0.5초간 0.1초 단위로 점멸 (0.05초 투명 -> 0.05초 불투명 x 5회 = 0.5초)[cite: 1]
        for (int i = 0; i < 5; i++)
        {
            spriteRenderer.color = new Color(1, 1, 1, 0.3f); // 반투명
            yield return new WaitForSeconds(0.05f);
            spriteRenderer.color = new Color(1, 1, 1, 1f);   // 원래 색상
            yield return new WaitForSeconds(0.05f);
        }

        isInvincible = false; // 무적 끄기 (다시 맞을 수 있음)
    }
    public void Heal(float amount)
    {
        currentHp = Mathf.Min(currentHp + amount, maxHp);
    }

}
