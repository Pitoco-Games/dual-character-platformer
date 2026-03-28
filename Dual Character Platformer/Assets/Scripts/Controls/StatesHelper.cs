using System;
using Combat;

namespace Controls.States
{
    public static class StatesHelper
    {
        public static AttackingBaseState GetAttackStateToChangeTo(CharacterActionManager actionManager, Type currentState)
        {
            if (actionManager.IsMeleeCharacter)
            {
                if (currentState == typeof(PlayerJumpingState) || currentState == typeof(PlayerFallingState))
                {
                    return new PlayerAirMeleeAttackState();
                }

                return new MeleeAttackState();
            }
            
            return new RangedAttackState();
        }
    }
}
