using System;
using UnityEngine;

namespace Movement
{
    public class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private float _speed;
        [SerializeField] private float _jumpSpeed;
        [SerializeField] private float _jumpMaxHeight;
        [SerializeField] private float _fallingSpeed;
        [SerializeField] private float _counterJumpGravity;
        [SerializeField] private float _fallingGravity;
        
        [SerializeField] private CircleCollider2D _circleCollider;

        public event Action<bool> OnGroundedValueChanged;

        private float _moveX;
           
        private float MoveAmount => _speed *  Time.deltaTime;
        private Coroutine _jumpCoroutine;
        private Coroutine _fallingCoroutine;
        private bool _isGrounded = true;
        
        //Jump
        private bool _isJumping;
        private float _jumpStartHeight;
        private float _jumpRelativeMaxHeight;
        private float JumpSpeedCorrected => _jumpSpeed * 100 * Time.deltaTime;
        private float FallingSpeedCorrected => _fallingSpeed * 100 * Time.deltaTime;
        
        //Grounded
        private float GroundedCheckDistance => _circleCollider.radius + 0.1f;

        public void Move(float direction)
        {
            _rigidbody.linearVelocityX = direction * MoveAmount;
        }

        public float GetCurrentRelativeMaxHeight()
        {
            float startingHeight = transform.position.y;
            return startingHeight + _jumpMaxHeight;
        }
        
        public bool DoJumpMovement(float maxHeight)
        {
            if (transform.position.y < maxHeight)
            {
                _rigidbody.linearVelocityY = JumpSpeedCorrected;
                return false;
            }
            
            if (_rigidbody.linearVelocityY > 0)
            {
                _rigidbody.linearVelocityY -= _counterJumpGravity * Time.deltaTime;
                return false;
            }
            
            return true;
        }
        
        public void DoFallMovement()
        {
            _rigidbody.linearVelocityY = -FallingSpeedCorrected;
        }

        public void StopAllMovement()
        {
            _rigidbody.linearVelocity = Vector2.zero;
        }

        public bool UpdateIsGrounded()
        {
            const string groundLayerName = "Ground";
            var raycast = Physics2D.Raycast(transform.position, Vector2.down, GroundedCheckDistance, LayerMask.GetMask(groundLayerName));
            
            bool previousIsGrounded = _isGrounded;
            _isGrounded = raycast.collider != null;

            if (previousIsGrounded != _isGrounded)
            {
                OnGroundedValueChanged?.Invoke(_isGrounded);
            }
            
            return _isGrounded;
        }
    }
}
