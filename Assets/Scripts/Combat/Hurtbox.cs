using UnityEngine;

namespace MansionOfAlice.Combat
{
    [RequireComponent(typeof(Collider2D))]
    public class Hurtbox : MonoBehaviour
    {
        public Health healthComponent;

        public void TakeDamage(DamageInfo damage)
        {
            if (healthComponent != null)
            {
                healthComponent.TakeDamage(damage);
            }
        }
    }
}
