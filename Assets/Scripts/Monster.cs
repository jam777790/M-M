using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class Monster : MonoBehaviour
{
    [Header("몬스터 데이터")]
    public MonsterData monsterData;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator; // 애니메이터 추가
    private Transform targetPlayer;

    private float currentHp;
    private bool isKnockbacked = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>(); // 컴포넌트 캐싱
    }

    private void Start()
    {
        targetPlayer = GameObject.FindGameObjectWithTag("Player").transform;

        if (monsterData != null)
        {
            currentHp = monsterData.maxHp;
            // 기획하신 다양한 스케일 적용
            transform.localScale = new Vector3(monsterData.scaleMultiplier, monsterData.scaleMultiplier, 1f);
        }
    }

    private void FixedUpdate()
    {
        // 넉백 중이거나 죽었거나 타겟이 없으면 추적 이동 중지
        if (isKnockbacked || targetPlayer == null || currentHp <= 0) return;

        Vector2 direction = (targetPlayer.position - transform.position).normalized;
        rb.linearVelocity = direction * monsterData.moveSpeed;
        spriteRenderer.flipX = direction.x < 0; // 좌우 반전
    }

    //  2주 차 무기(단검)가 몬스터와 부딪혔을 때 호출하는 함수!
    public void TakeDamage(float damage, Vector2 knockbackDir, float knockbackForce)
    {
        if (currentHp <= 0) return; // 이미 죽었다면 무시

        currentHp -= damage;

        //  에셋에 있는 Hit 애니메이션 실행
        if (animator != null)
            animator.SetTrigger("Hit");

        if (currentHp <= 0)
        {
            Die();
        }
        else
        {
            // 피격 시 넉백 처리 (기존 넉백을 취소하고 새로 시작)
            StopCoroutine("KnockbackRoutine");
            StartCoroutine(KnockbackRoutine(knockbackDir, knockbackForce));
        }
    }

    private IEnumerator KnockbackRoutine(Vector2 dir, float force)
    {
        isKnockbacked = true; // 이동 멈춤 플래그 켜기

        // 순간적인 물리적 힘(Impulse)으로 뒤로 밀어내기
        rb.linearVelocity = Vector2.zero;
        rb.AddForce(dir * force, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.2f); // 0.2초간 대기

        // 넉백 종료
        rb.linearVelocity = Vector2.zero;
        isKnockbacked = false;
    }

    private void Die()
    {
        // 죽었을 때 플레이어를 밀거나 겹치지 않도록 콜라이더 비활성화
        GetComponent<Collider2D>().enabled = false;
        rb.linearVelocity = Vector2.zero;

        //  에셋에 있는 Dead 애니메이션 실행
        if (animator != null)
            animator.SetTrigger("Dead");

        Debug.Log($"{monsterData.monsterName} 사망!");

        // 애니메이션이 재생될 시간(약 1초) 대기 후 파괴
        Destroy(gameObject, 1f);
    }
}