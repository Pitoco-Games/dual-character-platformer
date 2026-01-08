using System;
using System.Collections.Generic;
using Combat.MoveEffects;
using Movement;
using UnityEngine;

namespace Combat
{
    public class CharacterActionManager : MonoBehaviour
    {
        [SerializeField] private PlayerMovement _playerMovement;
        [SerializeField] private List<BaseAttackMoveEffect> _comboSequence;
        [SerializeField] private List<BaseAttackMoveEffect> _airComboSequence;
        [SerializeField] private Transform _attackPositionTransform;
        [SerializeField] private LayerMask _layersToIgnore;
        [SerializeField] private bool _isMeleeCharacter;
        
        public bool HasCompletedAirComboInThisJump {get; private set;}
        public BaseAttackMoveEffect CurrentAttackMoveEffect {get; private set;}
        public bool IsMeleeCharacter => _isMeleeCharacter;
        
        private int _comboIndex = 0;

        private void Awake()
        {
            _playerMovement.OnGroundedValueChanged += ResetHasCompletedAirComboInThisJump;
        }

        public void DoMeleeAttack(bool isGrounded)
        {
            if (!isGrounded && HasCompletedAirComboInThisJump)
            {
                return;
            }
            
            CurrentAttackMoveEffect = GetCurrentAttackMoveEffect(isGrounded);
            Collider2D[] hits = Physics2D.OverlapCircleAll(_attackPositionTransform.position, CurrentAttackMoveEffect.AttackSize, ~_layersToIgnore);
        
            CurrentAttackMoveEffect.Execute(hits);
        
            _comboIndex++;
            int comboLength = isGrounded ? _comboSequence.Count : _airComboSequence.Count;
            if (_comboIndex == comboLength)
            {
                _comboIndex = 0;
                CurrentAttackMoveEffect = _comboSequence[0];

                if (!isGrounded)
                {
                    HasCompletedAirComboInThisJump = true;
                }
            }
        }

        private BaseAttackMoveEffect GetCurrentAttackMoveEffect(bool isGrounded)
        {
            return isGrounded ? _comboSequence[_comboIndex] : _airComboSequence[_comboIndex];
        }

        public void ResetCombo()
        {
            _comboIndex = 0;
        }

        private void ResetHasCompletedAirComboInThisJump(bool isGrounded)
        {
            HasCompletedAirComboInThisJump = false;
        }

        private void OnDrawGizmos()
        {
            var attackMoveEffect = CurrentAttackMoveEffect != null ? CurrentAttackMoveEffect : _comboSequence[0]; 
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(_attackPositionTransform.position,
                attackMoveEffect.AttackSize);
        }
    }
}
