using System.Collections.Generic;
using UnityEngine;

namespace Controls.States
{
    public class StateMachine : MonoBehaviour
    {
        public string customName;

        private State _mainState = new PlayerIdleState();
        private Stack<State> _stateStack = new (); 

        public State CurrentState { get; private set; }

        private void Awake()
        {
            SetStateToMain();
        }

        void Update()
        {
            if (CurrentState != null)
            {
                CurrentState.OnUpdate();
            }
        }
    
        private void LateUpdate()
        {
            if (CurrentState != null)
            {
                CurrentState.OnLateUpdate();
            }
        }

        private void FixedUpdate()
        {
            if (CurrentState != null)
            {
                CurrentState.OnFixedUpdate();
            }
        }
    
        public void SetState(State newState)
        {
            if (CurrentState != null)
            {
                CurrentState.OnExit();
            }
            CurrentState = newState;
            CurrentState.OnEnter(this);
        }
    
        public void SetStateToMain()
        {
            SetState(_mainState);
        }

        public void PushState(State newState, State currentState)
        {
            _stateStack.Push(currentState);
            SetState(newState);
        }

        public void PopState()
        {
            State stackedState = _stateStack.Pop();
            SetState(stackedState);
        }

        public bool HasStackedStates()
        {
            return _stateStack.Count > 0;
        }
    }
}