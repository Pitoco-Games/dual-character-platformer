using UnityEngine;

namespace Controls.States
{
    public class RangedAttackState : AttackingBaseState
    {
        protected override bool IsGrounded => true;
    }   
}