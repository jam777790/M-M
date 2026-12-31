using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    [Tooltip("도달할 수 있는 최대 이동 속도")]
    [SerializeField] private float maxSpeed = 6.0f;

    [Tooltip("출발 시 최고속도에 도달하는 가속도 (수치가 클수록 빨리 가속됨)")]
    [SerializeField] private float acceleration = 25.0f;

    [Tooltip("멈출 때 속도가 0에 도달하는 감속도/제동력 (수치가 작을수록 길게 미끄러짐)")]
    [SerializeField] private float deceleration = 18.0f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private Vector2 rawInput;        // Input Action에서 받은 입력값
    private Vector2 targetVelocity;  // 입력에 따른 목표 속도 벡터
    private Vector2 currentVelocity; // 현재 프레임의 실제 속도

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// Player Input 컴포넌트의 Send Messages 방식 연동 메서드
    /// </summary>

    public void OnMove(InputValue value)
    {
        rawInput = value.Get<Vector2>();

        // 1. 대각선 속도 뻥튀기 방지 (정규화)
        Vector2 moveDirection = rawInput.magnitude > 1.0f ? rawInput.normalized : rawInput;
        // 2. 최종 목표 속도 계산 (입력이 없으면 Vector2.zero)
        targetVelocity = moveDirection * maxSpeed;

        // 3. 이동 입력 방향에 따른 스프라이트 좌우 반전
        if (rawInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (rawInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
    }

    private void FixedUpdate()
    {
        // 4. 입력 유무에 따른 가속/감속 분기 처리
        // 키를 누르고 있을 때는 acceleration(가속도) 적용, 뗐을 때는 deceleration(감속도) 적용
        float currentRate = (rawInput.sqrMagnitude > 0.01f) ? acceleration : deceleration;

        // 5. 현재 속도에서 목표 속도로 시간(FixedDeltaTime)에 맞춰 부드럽게 점진적 변경
        currentVelocity = Vector2.MoveTowards(
            currentVelocity,
            targetVelocity,
            currentRate * Time.fixedDeltaTime
        );

        // 6. 물리 엔진에 반영 (Unity 6 표준 linearVelocity)
        rb.linearVelocity = currentVelocity;
    }
}
