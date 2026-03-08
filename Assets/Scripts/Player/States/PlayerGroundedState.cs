using UnityEngine;

namespace MansionOfAlice.Player
{
    public class PlayerGroundedState : PlayerState
    {
        protected Vector2 input;

        public PlayerGroundedState(PlayerController player, PlayerStateMachine stateMachine) : base(player, stateMachine)
        {
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            input = player.InputHandler;

            if (player.JumpInput)
            {
                player.UseJumpInput();
                stateMachine.ChangeState(player.JumpState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
        }

        public override void Exit()
        {
            base.Exit();
        }
    }
}
