using Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controls.States
{
    public class PlayerJumpingState : PlayerMovingState
    {
        private float startingHeight;
        private float relativeMaxHeight;
        
        public override void OnEnter(StateMachine stateMachine)
        {
            base.OnEnter(stateMachine);

            relativeMaxHeight = _movement.GetCurrentRelativeMaxHeight();
            _controls.JumpAction.canceled += ChangeToFallingState;
        }

        public override void OnFixedUpdate()
        {
            UpdateHorizontalMovement();
            
            bool jumpReachedMaxHeight = _movement.DoJumpMovement(relativeMaxHeight);
            if (jumpReachedMaxHeight)
            {
                ChangeToFallingState(default);
            }
        }

        private void ChangeToFallingState(InputAction.CallbackContext _)
        {
            _stateMachine.SetState(new PlayerFallingState());
        }
        
        protected override void OnAttackInput(InputAction.CallbackContext _)
        {
            var actionManager = _stateMachine.GetComponent<CharacterActionManager>();
            _stateMachine.PushState(StatesHelper.GetAttackStateToChangeTo(actionManager, GetType()), new PlayerFallingState());
        }

        public override void OnExit()
        {
            base.OnExit();
            _controls.JumpAction.canceled -= ChangeToFallingState;
        }
    }
}