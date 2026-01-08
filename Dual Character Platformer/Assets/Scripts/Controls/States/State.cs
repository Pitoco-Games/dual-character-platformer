using System;
using UnityEngine;


namespace Controls.States
{
    public abstract class State
    {
        protected StateMachine _stateMachine;
        public event Action OnStateExit;

        public virtual void OnEnter(StateMachine stateMachine)
        {
            Debug.Log($"Entered {this.GetType().FullName} State");
            _stateMachine = stateMachine;
        }
    
        public virtual void OnUpdate() { }
        public virtual void OnFixedUpdate() { }
        public virtual void OnLateUpdate() { }

        public virtual void OnExit()
        {
            OnStateExit?.Invoke();
        }
    }
}