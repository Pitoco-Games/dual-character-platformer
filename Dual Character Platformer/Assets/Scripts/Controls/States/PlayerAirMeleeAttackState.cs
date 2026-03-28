using Movement;

namespace Controls.States
{
    public class PlayerAirMeleeAttackState : MeleeAttackState
    {
        protected override bool IsGrounded => false;
        
        private PlayerMovement _movement;

        public override void OnEnter(StateMachine stateMachine)
        {
            _movement = stateMachine.GetComponent<PlayerMovement>();
            _movement.StopAllMovement();
            
            base.OnEnter(stateMachine);
        }

        protected override bool CanCombo()
        {
            return base.CanCombo() && !_actionManager.HasCompletedAirComboInThisJump;
        }

        protected override void ChangeToPostComboState()
        {
            _stateMachine.SetState(new PlayerFallingState());
        }
    }
}