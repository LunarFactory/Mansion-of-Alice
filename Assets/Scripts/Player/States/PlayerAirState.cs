using UnityEngine;

namespace MansionOfAlice.Player
{
    public class PlayerAirState : PlayerState
    {
        protected Vector2 input;

        public PlayerAirState(PlayerController player, PlayerStateMachine stateMachine) : base(player, stateMachine)
        {
        }

        public override void Enter()
        {
            base.Enter();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();
            if (isExitingState) return;

            input = player.InputHandler;

            if (player.CheckIfGrounded() && player.RB.linearVelocity.y < 0.1f)
            {
                stateMachine.ChangeState(player.IdleState);
            }
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();
            
            // 공중에서도 X축 이동 허용 (필요시 감쇠 계수 적용 가능)
            player.SetVelocity(input.x * player.moveSpeed, player.RB.linearVelocity.y);
        }
    }
}
