using UnityEngine;

namespace MansionOfAlice.Combat
{
    public struct DamageInfo
    {
        public float damageAmount;
        public Vector2 knockbackForce;
        public GameObject instigator; // 공격 주체

        public DamageInfo(float damage, Vector2 knockback, GameObject instigator)
        {
            this.damageAmount = damage;
            this.knockbackForce = knockback;
            this.instigator = instigator;
        }
    }
}
