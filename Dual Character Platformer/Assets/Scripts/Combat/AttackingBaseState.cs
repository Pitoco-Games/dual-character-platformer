using UnityEngine;

namespace Controls.States
{
    public abstract class AttackingBaseState : State
    {
        protected bool WillCombo;
        protected float CurrentDuration;
        protected abstract bool IsGrounded { get; }
    
        public override void OnUpdate()
        {
            CurrentDuration += Time.deltaTime;
        }
    }
}