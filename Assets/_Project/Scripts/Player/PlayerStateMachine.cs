using UnityEngine;
using Kage.Core;

namespace Kage.Player
{
    /// <summary>
    /// Player FSM with all 13 states from GAMEPLAY_SPEC.md §4.1.
    /// Transition rules are table-driven — see GAMEPLAY_SPEC.md for the full matrix.
    /// </summary>
    public sealed class PlayerStateMachine
    {
        private readonly StateMachine<PlayerController> _machine;
        private readonly PlayerController _player;

        public PlayerStateMachine(PlayerController player)
        {
            _player = player;
            _machine = new StateMachine<PlayerController>(player);

            _machine.AddState(new IdleState());
            _machine.AddState(new RunState());
            _machine.AddState(new JumpState());
            _machine.AddState(new DoubleJumpState());
            _machine.AddState(new FallState());
            _machine.AddState(new WallSlideState());
            _machine.AddState(new WallJumpState());
            _machine.AddState(new DashState());
            _machine.AddState(new ShurikenThrowState());
            _machine.AddState(new ShadowDecoyState());
            _machine.AddState(new HurtState());
            _machine.AddState(new DeathState());
            _machine.AddState(new RespawnState());
        }

        public void Initialize()
        {
            // States self-register in constructor
        }

        public void Tick(float deltaTime) => _machine.Tick(deltaTime);

        public void TransitionTo<T>() where T : IState<PlayerController>
        {
            _machine.TransitionTo<T>();
        }

        public bool IsInState<T>() where T : IState<PlayerController>
        {
            return _machine.IsInState<T>();
        }
    }

    // === Concrete States ===

    public sealed class IdleState : IState<PlayerController>
    {
        public void Enter(PlayerController owner) { }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            owner.Move(0);
            owner.ApplyGravity();

            var input = UnityEngine.Input.GetAxisRaw("Horizontal");
            if (Mathf.Abs(input) > 0.1f)
                owner.StateMachine.TransitionTo<RunState>();
            else if (!owner.IsGrounded)
                owner.StateMachine.TransitionTo<FallState>();
        }
    }

    public sealed class RunState : IState<PlayerController>
    {
        public void Enter(PlayerController owner) { }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            var input = UnityEngine.Input.GetAxisRaw("Horizontal");
            owner.Move(input);
            owner.ApplyGravity();

            if (Mathf.Abs(input) < 0.1f)
                owner.StateMachine.TransitionTo<IdleState>();
            else if (!owner.IsGrounded)
                owner.StateMachine.TransitionTo<FallState>();
        }
    }

    public sealed class JumpState : IState<PlayerController>
    {
        public void Enter(PlayerController owner)
        {
            owner.Jump();
        }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            owner.ApplyGravity();
            var input = UnityEngine.Input.GetAxisRaw("Horizontal");
            owner.Move(input);

            if (UnityEngine.Input.GetKeyUp(UnityEngine.KeyCode.Space))
                owner.JumpCut();

            if (owner.rb.velocity.y < 0)
                owner.StateMachine.TransitionTo<FallState>();

            // Double jump
            if (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Space) && owner.jumpsRemaining > 0)
                owner.StateMachine.TransitionTo<DoubleJumpState>();
        }
    }

    public sealed class DoubleJumpState : IState<PlayerController>
    {
        public void Enter(PlayerController owner)
        {
            owner.Jump(isDoubleJump: true);
        }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            owner.ApplyGravity();
            var input = UnityEngine.Input.GetAxisRaw("Horizontal");
            owner.Move(input);

            if (owner.rb.velocity.y < 0)
                owner.StateMachine.TransitionTo<FallState>();
        }
    }

    public sealed class FallState : IState<PlayerController>
    {
        public void Enter(PlayerController owner) { }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            owner.ApplyGravity();
            var input = UnityEngine.Input.GetAxisRaw("Horizontal");
            owner.Move(input);

            if (owner.IsGrounded)
                owner.StateMachine.TransitionTo<IdleState>();
            else if (owner.IsWallSliding)
                owner.StateMachine.TransitionTo<WallSlideState>();
        }
    }

    public sealed class WallSlideState : IState<PlayerController>
    {
        public void Enter(PlayerController owner) { }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            // Clamp fall speed while wall sliding
            if (owner.rb.velocity.y < -owner.config.WallSlideMaxSpeed)
                owner.rb.velocity = new Vector2(owner.rb.velocity.x, -owner.config.WallSlideMaxSpeed);

            if (UnityEngine.Input.GetKeyDown(UnityEngine.KeyCode.Space))
                owner.StateMachine.TransitionTo<WallJumpState>();
            else if (owner.IsGrounded)
                owner.StateMachine.TransitionTo<IdleState>();
            else if (!owner.IsWallSliding)
                owner.StateMachine.TransitionTo<FallState>();
        }
    }

    public sealed class WallJumpState : IState<PlayerController>
    {
        public void Enter(PlayerController owner)
        {
            owner.WallJump();
        }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            owner.ApplyGravity();
            if (owner.rb.velocity.y < 0)
                owner.StateMachine.TransitionTo<FallState>();
        }
    }

    public sealed class DashState : IState<PlayerController>
    {
        private float _dashTimer;

        public void Enter(PlayerController owner)
        {
            _dashTimer = owner.config.DashDuration;
            var direction = new Vector2(Mathf.Sign(owner.transform.localScale.x), 0);
            owner.StartDash(direction);
        }

        public void Exit(PlayerController owner)
        {
            owner.EndDash();
        }

        public void Tick(PlayerController owner, float deltaTime)
        {
            _dashTimer -= deltaTime;
            if (_dashTimer <= 0)
                owner.StateMachine.TransitionTo<FallState>();
        }
    }

    public sealed class ShurikenThrowState : IState<PlayerController>
    {
        public void Enter(PlayerController owner)
        {
            owner.UseShuriken();
            // Spawn shuriken projectile via PoolManager
        }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            // Brief state — returns to previous state immediately
            owner.StateMachine.TransitionTo<IdleState>();
        }
    }

    public sealed class ShadowDecoyState : IState<PlayerController>
    {
        public void Enter(PlayerController owner)
        {
            // Spawn decoy prefab, drop aggro
        }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            owner.StateMachine.TransitionTo<IdleState>();
        }
    }

    public sealed class HurtState : IState<PlayerController>
    {
        private float _hurtTimer;

        public void Enter(PlayerController owner)
        {
            _hurtTimer = owner.config.HurtIFrames;
        }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            _hurtTimer -= deltaTime;
            owner.ApplyGravity();
            if (_hurtTimer <= 0)
                owner.StateMachine.TransitionTo<FallState>();
        }
    }

    public sealed class DeathState : IState<PlayerController>
    {
        public void Enter(PlayerController owner)
        {
            // Play death VFX, disable input
        }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            // Wait for respawn trigger
        }
    }

    public sealed class RespawnState : IState<PlayerController>
    {
        public void Enter(PlayerController owner) { }
        public void Exit(PlayerController owner) { }

        public void Tick(PlayerController owner, float deltaTime)
        {
            owner.StateMachine.TransitionTo<IdleState>();
        }
    }
}
