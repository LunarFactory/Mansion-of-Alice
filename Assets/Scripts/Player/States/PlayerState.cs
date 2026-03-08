using UnityEngine;

namespace MansionOfAlice.Player
{
    public abstract class PlayerState
    {
        protected PlayerStateMachine stateMachine;
        protected PlayerController player;

        public PlayerState(PlayerController player, PlayerStateMachine stateMachine)
        {
            this.player = player;
            this.stateMachine = stateMachine;
        }

        public virtual void Enter() { }
        public virtual void LogicUpdate() { }
        public virtual void PhysicsUpdate() { }
        public virtual void Exit() { }
    }
}
