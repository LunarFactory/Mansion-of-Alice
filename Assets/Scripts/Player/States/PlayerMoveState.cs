using UnityEngine;

namespace MansionOfAlice.Player
{
    public class PlayerMoveState : PlayerGroundedState
    {
        public PlayerMoveState(PlayerController player, PlayerStateMachine stateMachine) : base(player, stateMachine)
        {
        }

        public override void Enter()
        {
            base.Enter();
            if (player.Anim != null) player.Anim.SetBool("isMoving", true);
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();
            if (isExitingState) return;

            if (input.x == 0)
            {
                stateMachine.ChangeState(player.IdleState);
            }
            else if (player.Anim != null)
            {
                // 이동 속도 증가율에 비례하여 달리기 애니메이션 재생 속도 조절
                player.Anim.speed = player.moveSpeed / player.baseMoveSpeed;
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            player.SetVelocity(input.x * player.moveSpeed, player.RB.linearVelocity.y);
        }
    }
}
