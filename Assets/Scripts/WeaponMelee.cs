using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
public class WeaponMelee : MonoBehaviour
{
    [Header("근접 무기 프리팹")]
    public GameObject meleePrefab;

    [Header("무기 스펙")]
    public float attackCooldown = 1.5f; // 1.5초마다 1번씩 휘두름
    public float damage = 15f;
    public float knockbackForce = 5f;
    public float attackOffset = 0.5f; // 캐릭터 중심에서 얼마나 떨어져서 휘두를지 거리

    private float timer;
    private PlayerMovement playerMovement;

    private void Awake()
    {
        playerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        timer += Time.deltaTime;

        if (timer >= attackCooldown)
        {
            Attack();
            timer = 0f;
        }
    }

    private void Attack()
    {
        if (meleePrefab == null) return;

        // 1. 플레이어의 마지막 이동 방향 가져오기
        Vector2 dir = playerMovement.LastMoveDirection;

        // 2. 플레이어 위치 기준 정면으로 offset만큼 떨어진 위치 지정
        Vector3 spawnPos = transform.position + (Vector3)(dir * attackOffset);

        // 3. 무기 생성 및 방향 전달 (180도 회전은 MeleeSlash 내부 코루틴에서 알아서 처리됨)
        GameObject meleeObj = Instantiate(meleePrefab, spawnPos, Quaternion.identity);
        MeleeSlash slash = meleeObj.GetComponent<MeleeSlash>();

        if (slash != null)
        {
            slash.Setup(damage, knockbackForce, dir);
        }
    }
}