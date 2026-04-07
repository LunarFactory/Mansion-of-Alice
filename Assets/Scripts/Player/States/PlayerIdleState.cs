using UnityEngine;

namespace MansionOfAlice.Player
{
    public class PlayerIdleState : PlayerGroundedState
    {
        public PlayerIdleState(PlayerController player, PlayerStateMachine stateMachine) : base(player, stateMachine)
        {
        }

        public override void Enter()
        {
            base.Enter();
            if (player.Anim != null) 
            {
                player.Anim.SetBool("isMoving", false);
                player.Anim.speed = 1f; // 대기 애니메이션은 원래 속도로 복구
            }
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();
            if (isExitingState) return;

            if (input.x != 0)
            {
                stateMachine.ChangeState(player.MoveState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            player.SetVelocity(0f, player.RB.linearVelocity.y);
        }
    }
}
