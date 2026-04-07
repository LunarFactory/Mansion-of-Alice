using UnityEngine;

namespace MansionOfAlice.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        public PlayerStateMachine StateMachine { get; private set; }

        public PlayerIdleState IdleState { get; private set; }
        public PlayerMoveState MoveState { get; private set; }
        public PlayerJumpState JumpState { get; private set; }
        public PlayerAirState AirState { get; private set; }
        // public PlayerSkillState SkillState { get; private set; }

        public Rigidbody2D RB { get; private set; }
        public Animator Anim { get; private set; }
        public Collider2D Coll { get; private set; }

        [Header("Movement Settings")]
        public float moveSpeed = 8f;
        public float jumpForce = 16f;
        [Tooltip("애니메이션 배속 계산을 위한 기본 이동 속도")]
        public float baseMoveSpeed = 8f;

        [Header("Collision Checks")]
        public Transform groundCheck;
        public float groundCheckRadius = 0.2f;
        public LayerMask whatIsGround;

        // Input
        public Vector2 InputHandler { get; private set; }
        public bool JumpInput { get; private set; }

        enum FacingDirection { Right, Left }
        private FacingDirection currentFacing = FacingDirection.Right;

        private void Awake()
        {
            StateMachine = new PlayerStateMachine();
            
            IdleState = new PlayerIdleState(this, StateMachine);
            MoveState = new PlayerMoveState(this, StateMachine);
            JumpState = new PlayerJumpState(this, StateMachine);
            AirState = new PlayerAirState(this, StateMachine);

            RB = GetComponent<Rigidbody2D>();
            Anim = GetComponentInChildren<Animator>();
            Coll = GetComponent<Collider2D>();
            RB.constraints = RigidbodyConstraints2D.FreezeRotation; // 회전 방지

            // 벽에 붙는 버그(마찰력) 해결을 위해 마찰이 0인 물리 매테리얼을 런타임에 적용
            PhysicsMaterial2D noFrictionMat = new PhysicsMaterial2D("NoFriction");
            noFrictionMat.friction = 0f;
            noFrictionMat.bounciness = 0f;
            Coll.sharedMaterial = noFrictionMat;

            if (groundCheck == null)
            {
                groundCheck = transform.Find("GroundCheck");
            }
            if (whatIsGround == 0)
            {
                whatIsGround = LayerMask.GetMask("Default");
            }
        }

        private void Start()
        {
            StateMachine.Initialize(IdleState);
        }

        private void Update()
        {
            // Input System 키보드 감지
            float xInput = 0f;
            float yInput = 0f;

            if (UnityEngine.InputSystem.Keyboard.current != null)
            {
                if (UnityEngine.InputSystem.Keyboard.current.leftArrowKey.isPressed || UnityEngine.InputSystem.Keyboard.current.aKey.isPressed) xInput = -1f;
                else if (UnityEngine.InputSystem.Keyboard.current.rightArrowKey.isPressed || UnityEngine.InputSystem.Keyboard.current.dKey.isPressed) xInput = 1f;
                
                if (UnityEngine.InputSystem.Keyboard.current.upArrowKey.isPressed || UnityEngine.InputSystem.Keyboard.current.wKey.isPressed) yInput = 1f;
                else if (UnityEngine.InputSystem.Keyboard.current.downArrowKey.isPressed || UnityEngine.InputSystem.Keyboard.current.sKey.isPressed) yInput = -1f;

                if (UnityEngine.InputSystem.Keyboard.current.spaceKey.wasPressedThisFrame)
                {
                    JumpInput = true;
                }
            }

            InputHandler = new Vector2(xInput, yInput);

            StateMachine.CurrentState.LogicUpdate();
            CheckFacingDirection();
        }

        public void UseJumpInput()
        {
            JumpInput = false;
        }

        private void FixedUpdate()
        {
            StateMachine.CurrentState.PhysicsUpdate();
        }

        public void SetVelocity(float xVelocity, float yVelocity)
        {
            RB.linearVelocity = new Vector2(xVelocity, yVelocity);
        }

        public bool CheckIfGrounded()
        {
            // groundCheck Transform이 엉뚱한 위치에 있을 수 있으므로 플레이어 Collider의 하단 중앙을 동적으로 계산합니다.
            Vector2 checkPosition = Coll != null ? new Vector2(Coll.bounds.center.x, Coll.bounds.min.y) : (Vector2)groundCheck.position;

            Collider2D[] colliders = Physics2D.OverlapCircleAll(checkPosition, groundCheckRadius, whatIsGround);
            foreach (var col in colliders)
            {
                if (col.gameObject != this.gameObject)
                    return true;
            }
            return false;
        }

        private void CheckFacingDirection()
        {
            if (InputHandler.x > 0 && currentFacing == FacingDirection.Left)
                Flip();
            else if (InputHandler.x < 0 && currentFacing == FacingDirection.Right)
                Flip();
        }

        private void Flip()
        {
            currentFacing = currentFacing == FacingDirection.Right ? FacingDirection.Left : FacingDirection.Right;
            transform.Rotate(0f, 180f, 0f);
        }
    }
}
