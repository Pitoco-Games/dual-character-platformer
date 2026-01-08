using Combat;
using UnityEngine.InputSystem;

namespace Controls.States
{
    public class PlayerFallingState : PlayerMovingState
    {
        public override void OnFixedUpdate()
        {
            _movement.DoFallMovement();
            float horizontalMovement = UpdateHorizontalMovement();

            if (_movement.UpdateIsGrounded())
            {
                _stateMachine.SetState(horizontalMovement != 0 ? new PlayerMovingState() : new PlayerIdleState());
            }
        }
        
        protected override void OnAttackInput(InputAction.CallbackContext _)
        {
            var actionManager = _stateMachine.GetComponent<CharacterActionManager>();
            _stateMachine.SetState(StatesHelper.GetAttackStateToChangeTo(actionManager, GetType()));
        }
    }   
}