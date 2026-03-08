using UnityEngine;

namespace MansionOfAlice.Combat
{
    [RequireComponent(typeof(Collider2D))]
    public class Hitbox : MonoBehaviour
    {
        public float damageAmount = 10f;
        public Vector2 knockbackForce = new Vector2(5f, 5f);

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.TryGetComponent<Hurtbox>(out Hurtbox hurtbox))
            {
                // 자기 자신(공격 주체)을 instigator로 전달
                GameObject instigator = transform.root.gameObject;
                DamageInfo damage = new DamageInfo(damageAmount, knockbackForce, instigator);
                hurtbox.TakeDamage(damage);
            }
        }
    }
}
