using Combat;
using Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controls.States
{
    //TODO: Consider using this as the base state to avoid frequent changing of states when changing directions
    public class PlayerMovingState : State
    {
        protected PlayerMovement _movement;
        protected PlayerControls _controls;
        
        public override void OnEnter(StateMachine stateMachine)
        {
            base.OnEnter(stateMachine);
            
            _controls = stateMachine.GetComponent<PlayerControls>();
            _movement = stateMachine.GetComponent<PlayerMovement>();

            _controls.AttackAction.performed += OnAttackInput;
            _controls.JumpAction.performed += OnJumpInput;
        }

        public override void OnFixedUpdate()
        {
            if (StartFallingIfNotGrounded())
            {
                return;
            }
            
            var horizontalMoveDir = UpdateHorizontalMovement();
            
            if (horizontalMoveDir == 0)
            {
                _stateMachine.SetStateToMain();
            }
        }

        protected bool StartFallingIfNotGrounded()
        {
            if (!_movement.UpdateIsGrounded())
            {
                _stateMachine.SetState(new PlayerFallingState());
                return true;
            }
            
            return false;
        }

        protected float UpdateHorizontalMovement()
        {
            float horizontalMoveDir = _controls.MovementAction.ReadValue<Vector2>().x;
            _movement.Move(horizontalMoveDir);
            return horizontalMoveDir;
        }

        protected virtual void OnAttackInput(InputAction.CallbackContext _)
        {
            var actionManager = _stateMachine.GetComponent<CharacterActionManager>();
            _stateMachine.SetState(StatesHelper.GetAttackStateToChangeTo(actionManager, GetType()));
        }

        private void OnJumpInput(InputAction.CallbackContext _)
        {
            if (_movement.UpdateIsGrounded())
            {
                _stateMachine.SetState(new PlayerJumpingState());
            }
        }
        
        public override void OnExit()
        {
            base.OnExit();
            _controls.AttackAction.performed -= OnAttackInput;
            _controls.JumpAction.performed -= OnJumpInput;
        }
    }   
}