using UnityEngine;
using Kage.Core;
using Kage.Data;

namespace Kage.Player
{
    /// <summary>
    /// Player controller with full FSM: Idle, Run, Jump, DoubleJump, Fall,
    /// WallSlide, WallJump, Dash, ShurikenThrow, ShadowDecoy, Hurt, Death, Respawn.
    /// All tuning values from GameConfig SO — never hardcoded.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private GameConfig _config;
        [SerializeField] private Transform _groundCheck;
        [SerializeField] private Transform _wallCheck;
        [SerializeField] private LayerMask _groundLayer;
        [SerializeField] private LayerMask _wallLayer;

        [Header("Visual")]
        [SerializeField] private SpriteRenderer _spriteRenderer;
        [SerializeField] private Animator _animator;

        // Components
        private Rigidbody2D _rb;
        private Collider2D _collider;
        private PlayerStateMachine _stateMachine;
        private PlayerCombat _combat;
        private PlayerSkills _skills;

        // Movement state
        private float _moveInput;
        private float _lastGroundedTime;
        private float _lastJumpPressedTime;
        private bool _isGrounded;
        private bool _isWallSliding;
        private int _jumpsRemaining;
        private Vector2 _lastPanelDirection;

        // Stats (modified by skills/artifacts)
        public int CurrentHP { get; private set; }
        public int MaxHP { get; private set; }
        public int CurrentShuriken { get; private set; }
        public int MaxShuriken { get; private set; }

        public bool IsGrounded => _isGrounded;
        public bool IsDashing => _stateMachine?.IsInState<DashState>() == true;
        public bool IsInvincible => _stateMachine?.IsInState<HurtState>() == true || IsDashing;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _collider = GetComponent<Collider2D>();
            _stateMachine = new PlayerStateMachine(this);
            _combat = GetComponent<PlayerCombat>();
            _skills = GetComponent<PlayerSkills>();

            MaxHP = _config.BaseHP;
            CurrentHP = MaxHP;
            MaxShuriken = _config.ShurikenMaxAmmo;
            CurrentShuriken = MaxShuriken;
        }

        private void Start()
        {
            _stateMachine.Initialize();
            _stateMachine.TransitionTo<IdleState>();
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            ReadInput();
            CheckGrounded();
            CheckWallSlide();
            _stateMachine.Tick(deltaTime);
            UpdateAnimation();
        }

        private void FixedUpdate()
        {
            // Physics is handled in states via Move()
        }

        private void ReadInput()
        {
            var input = UnityEngine.InputSystem.Mouse.current;
            // Input System integration — read from InputActions asset
            // _moveInput = _inputActions.Move.ReadValue<Vector2>().x;
            // For now, placeholder:
            _moveInput = Input.GetAxisRaw("Horizontal");
        }

        private void CheckGrounded()
        {
            _isGrounded = Physics2D.OverlapCircle(_groundCheck.position, 0.2f, _groundLayer);
            if (_isGrounded)
            {
                _lastGroundedTime = Time.time;
                _jumpsRemaining = 2; // double jump
            }
        }

        private void CheckWallSlide()
        {
            _isWallSliding = Physics2D.OverlapCircle(_wallCheck.position, 0.2f, _wallLayer)
                && _moveInput != 0
                && !_isGrounded
                && _rb.velocity.y < 0;
        }

        // === Public API for states ===

        public void Move(float direction)
        {
            var targetSpeed = direction * _config.RunSpeed;
            var accel = Mathf.Abs(targetSpeed) > Mathf.Abs(_rb.velocity.x)
                ? _config.Acceleration
                : _config.Deceleration;

            var newSpeed = Mathf.MoveTowards(_rb.velocity.x, targetSpeed, accel * Time.fixedDeltaTime);
            _rb.velocity = new Vector2(newSpeed, _rb.velocity.y);
        }

        public void ApplyGravity()
        {
            var gravityMult = _rb.velocity.y < 0 ? _config.FallMultiplier : 1f;
            _rb.velocity += Vector2.up * (-_config.Gravity * gravityMult * Time.fixedDeltaTime);
            _rb.velocity = Vector2.ClampMagnitude(_rb.velocity, _config.MaxFallSpeed);
        }

        public void Jump(bool isDoubleJump = false)
        {
            var velocity = isDoubleJump ? _config.DoubleJumpVelocity : _config.JumpVelocity;
            if (isDoubleJump)
                velocity *= (1f + _config.DoubleJumpHeightBonus * (_skills?.DoubleJumpLevel ?? 0));
            _rb.velocity = new Vector2(_rb.velocity.x, velocity);
            _jumpsRemaining--;
        }

        public void JumpCut()
        {
            if (_rb.velocity.y > 0)
                _rb.velocity = new Vector2(_rb.velocity.x, _rb.velocity.y * _config.JumpCutMultiplier);
        }

        public void WallJump()
        {
            var direction = Mathf.Sign(transform.localScale.x) * -1;
            _rb.velocity = new Vector2(
                _config.WallJumpImpulse.x * direction,
                _config.WallJumpImpulse.y
            );
            _jumpsRemaining = 1; // reset double jump after wall jump
        }

        public void StartDash(Vector2 direction)
        {
            _rb.velocity = direction.normalized * _config.DashSpeed;
            _rb.gravityScale = 0;
        }

        public void EndDash()
        {
            _rb.gravityScale = 1;
            _rb.velocity *= 0.5f;
        }

        public void TakeDamage(int amount, Vector2 knockback)
        {
            if (IsInvincible) return;
            CurrentHP -= amount;
            _rb.velocity = knockback;
            _stateMachine.TransitionTo<HurtState>();

            if (CurrentHP <= 0)
                _stateMachine.TransitionTo<DeathState>();
        }

        public void Heal(int amount)
        {
            CurrentHP = Mathf.Min(MaxHP, CurrentHP + amount);
        }

        public void AddShuriken(int amount)
        {
            CurrentShuriken = Mathf.Min(MaxShuriken, CurrentShuriken + amount);
        }

        public bool UseShuriken()
        {
            if (CurrentShuriken <= 0) return false;
            CurrentShuriken--;
            return true;
        }

        public void Respawn(Vector3 position)
        {
            transform.position = position;
            _rb.velocity = Vector2.zero;
            CurrentHP = MaxHP;
            CurrentShuriken = MaxShuriken;
            _stateMachine.TransitionTo<IdleState>();
        }

        private void UpdateAnimation()
        {
            if (_animator == null) return;
            _animator.SetFloat("Speed", Mathf.Abs(_rb.velocity.x));
            _animator.SetBool("Grounded", _isGrounded);
            _animator.SetBool("WallSliding", _isWallSliding);
            _animator.SetFloat("VerticalVelocity", _rb.velocity.y);
        }

        private void OnDrawGizmosSelected()
        {
            if (_groundCheck != null)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawWireSphere(_groundCheck.position, 0.2f);
            }
            if (_wallCheck != null)
            {
                Gizmos.color = Color.blue;
                Gizmos.DrawWireSphere(_wallCheck.position, 0.2f);
            }
        }
    }
}
