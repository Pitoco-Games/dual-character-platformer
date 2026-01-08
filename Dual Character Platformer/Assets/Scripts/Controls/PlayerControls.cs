using System;
using Movement;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Controls
{
    public class PlayerControls : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _movement;
        
        private InputAction _movementAction;
        private InputAction _jumpAction ;
        private InputAction _attackAction;

        public InputAction MovementAction
        {
            get => _movementAction ?? InputSystem.actions.FindAction("Move");
            private set => _movementAction = value;
        }

        public InputAction JumpAction
        {
            get => _jumpAction ?? InputSystem.actions.FindAction("Jump");
            private set => _jumpAction  = value;
        }

        public InputAction AttackAction
        {
            get => _attackAction ?? InputSystem.actions.FindAction("Attack");
            private set => _attackAction = value;
        }

        private void Awake()
        {
            MovementAction = InputSystem.actions.FindAction("Move");
            JumpAction = InputSystem.actions.FindAction("Jump");
            AttackAction = InputSystem.actions.FindAction("Attack");
        }
    }
}