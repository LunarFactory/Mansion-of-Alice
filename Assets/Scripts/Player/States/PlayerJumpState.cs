using UnityEngine;

namespace MansionOfAlice.Player
{
    public class PlayerJumpState : PlayerState
    {
        protected Vector2 input;

        public PlayerJumpState(PlayerController player, PlayerStateMachine stateMachine) : base(player, stateMachine)
        {
        }

        public override void Enter()
        {
            base.Enter();
            player.SetVelocity(player.RB.linearVelocity.x, player.jumpForce);
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();
            if (isExitingState) return;

            input = player.InputHandler;

            if (player.RB.linearVelocity.y < 0)
            {
                stateMachine.ChangeState(player.AirState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            player.SetVelocity(input.x * player.moveSpeed, player.RB.linearVelocity.y);
        }
    }
}
