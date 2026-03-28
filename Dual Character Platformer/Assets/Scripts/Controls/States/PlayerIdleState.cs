using Combat;
using Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controls.States
{
    public class PlayerIdleState : State
    {
        private PlayerControls _playerControls;
        private CharacterActionManager _actionManager;

        public override void OnEnter(StateMachine stateMachine)
        {
            base.OnEnter(stateMachine);
            
            _playerControls = stateMachine.GetComponent<PlayerControls>();
            
            if (!stateMachine.GetComponent<PlayerMovement>().UpdateIsGrounded())
            {
                _stateMachine.SetState(new PlayerFallingState());
            }
        
            _actionManager = stateMachine.GetComponent<CharacterActionManager>();
            
            _playerControls.MovementAction.performed += OnMovementInput;
            _playerControls.AttackAction.performed += OnAttackInput;
            _playerControls.JumpAction.performed += OnJumpInput;
        }

        private void OnMovementInput(InputAction.CallbackContext _)
        {
            _stateMachine.SetState(new PlayerMovingState());
        }

        private void OnAttackInput(InputAction.CallbackContext _)
        {
            var actionManager = _stateMachine.GetComponent<CharacterActionManager>();
            _stateMachine.SetState(StatesHelper.GetAttackStateToChangeTo(actionManager, GetType()));
        }

        private void OnJumpInput(InputAction.CallbackContext _)
        {
            _stateMachine.SetState(new PlayerJumpingState());
        }

        public override void OnExit()
        {
            base.OnExit();
            
            _playerControls.MovementAction.performed -= OnMovementInput;
            _playerControls.AttackAction.performed -= OnAttackInput;
            _playerControls.JumpAction.performed -= OnJumpInput;
        }
    }
}