using UnityEngine;

namespace MansionOfAlice.Player
{
    public class PlayerJumpState : PlayerState
    {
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

            if (player.RB.linearVelocity.y < 0)
            {
                stateMachine.ChangeState(player.AirState);
            }
        }
    }
}
