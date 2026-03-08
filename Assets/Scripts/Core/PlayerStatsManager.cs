using UnityEngine;

namespace MansionOfAlice.Core
{
    // 로그라이크 진행 중 획득하는 스탯이나 유물(Relic) 등을 중앙 관리
    public class PlayerStatsManager : MonoBehaviour
    {
        public static PlayerStatsManager Instance { get; private set; }

        [Header("Run Stats")]
        public float extraHealth = 0f;
        public float attackDamageMultiplier = 1f;
        public float movespeedMultiplier = 1f;
        public float skillCooldownReduction = 0f;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        public void ResetStats()
        {
            extraHealth = 0f;
            attackDamageMultiplier = 1f;
            movespeedMultiplier = 1f;
            skillCooldownReduction = 0f;
        }

        public void AddRelicEffect(string relicType, float value)
        {
            switch (relicType)
            {
                case "Health":
                    extraHealth += value;
                    break;
                case "Attack":
                    attackDamageMultiplier += value;
                    break;
                case "Speed":
                    movespeedMultiplier += value;
                    break;
                case "Cooldown":
                    skillCooldownReduction += value;
                    break;
            }
            
            // TODO: 현재 씬의 플레이어 컨트롤러/체력에 이벤트 발송하여 즉시 스탯 업데이트
        }
    }
}
