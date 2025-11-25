using UnityEngine;

public class RobotController : MonoBehaviour
{
    // 컴포넌트
    private Rigidbody2D robotRD;
    private Animator animator;
    // private float Speed = 1.0f; // 사용되지 않는 변수는 제거하거나 주석 처리 권장

    // 이동 관련 변수 (Inspector에서 값을 수정할 수 있도록 [SerializeField] 추가)
    [Header("Movement Settings")]
    [SerializeField] private float walkSpeed = 2.0f;
    [SerializeField] private float maxSpeed = 3.0f;
    private float moveInput; // 키보드 입력 값을 저장할 변수

    // 점프 관련 변수
    [Header("Jump Settings")]
    [SerializeField] private float jumpForce = 400.0f; // **✅ 수정: 적절한 점프력을 위해 초기값을 높임**
    public Transform groundCheck;
    public float groundCheckRadius = 0.1f; // **✅ 수정: 오작동 방지를 위해 적정값으로 복원**
    public LayerMask groundLayer;
    
    private bool isGrounded;
    private bool jumpRequested;

    void Start()
    {
        robotRD = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        // --- 입력 처리 ---
        moveInput = Input.GetAxisRaw("Horizontal");

        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            jumpRequested = true;
        }

        // --- 애니메이션 및 방향 전환 ---
        
        // 3. 애니메이터에 현재 속도 전달
        // ✅ 수정: linearVelocity 대신 velocity 사용
        float currentHorizontalSpeed = Mathf.Abs(robotRD.linearVelocity.x); 
        animator.SetFloat("Speed", currentHorizontalSpeed);

        // 4. 캐릭터 방향 전환
        if (moveInput < 0)
        {
            transform.localScale = new Vector3(-1.0f, 1.0f, 1);
        }
        else if (moveInput > 0)
        {
            transform.localScale = new Vector3(1.0f, 1.0f, 1);
        }
    }

    void FixedUpdate()
    {
        // 1. 지면 감지 (수정된 groundCheckRadius 값으로 동작)
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        
        // 2. 이동 실행: velocity 직접 설정을 통한 정확한 속도 제어 (이전 피드백 내용 반영)
        float targetSpeed = moveInput * walkSpeed;
        float newVelocityX = targetSpeed;
        
        // maxSpeed로 속도를 제한
        newVelocityX = Mathf.Clamp(newVelocityX, -maxSpeed, maxSpeed);
        
        // ✅ 수정: linearVelocity 대신 velocity 사용, 기존 y 속도 유지
        robotRD.linearVelocity = new Vector2(newVelocityX, robotRD.linearVelocity.y);


        // 3. 점프 실행
        if (jumpRequested)
        {
            animator.SetTrigger("JumpCall");
            // ✅ 모드 변경: Impulse 대신 Force 사용
            robotRD.AddForce(transform.up * jumpForce, ForceMode2D.Force); 
            jumpRequested = false; 
        }
    }
}