using Combat;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controls.States
{
    public class MeleeAttackState : AttackingBaseState
    {
        private PlayerControls _playerControls;
        protected CharacterActionManager _actionManager;
        protected override bool IsGrounded => true;

        public override void OnEnter(StateMachine stateMachine)
        {
            Debug.Log("Entering MeleeAttackState");
            base.OnEnter(stateMachine);
            _playerControls = stateMachine.GetComponent<PlayerControls>();
            _actionManager = stateMachine.GetComponent<CharacterActionManager>();
        
            _playerControls.AttackAction.performed += OnAttackInput;

            _actionManager.DoMeleeAttack(IsGrounded);
        }

        private void OnAttackInput(InputAction.CallbackContext _)
        {
            if (CanCombo())
            {
                WillCombo = true;
            }
        }

        protected virtual bool CanCombo()
        {
            return !_actionManager.CurrentAttackMoveEffect.IsActionDone(base.CurrentDuration);
        }


        public override void OnUpdate()
        {
            base.OnUpdate();
        
            if (_actionManager.CurrentAttackMoveEffect.IsWindingUp(base.CurrentDuration))
            {
                return;
            }

            if (_actionManager.CurrentAttackMoveEffect.IsWithinComboWindow(base.CurrentDuration)
                && WillCombo)
            {
                _actionManager.DoMeleeAttack(IsGrounded);
                WillCombo = false;
                base.CurrentDuration = 0;
            }

            if (_actionManager.CurrentAttackMoveEffect.IsActionDone(base.CurrentDuration))
            {
                _actionManager.ResetCombo();

                ChangeToPostComboState();
            }
        }

        protected virtual void ChangeToPostComboState()
        {
            _stateMachine.SetStateToMain();
        }
    
        public override void OnExit()
        {
            base.OnExit();
            _playerControls.AttackAction.performed -= OnAttackInput;
        }
    }
   
}