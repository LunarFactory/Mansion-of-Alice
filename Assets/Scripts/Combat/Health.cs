using UnityEngine;
using UnityEngine.Events;

namespace MansionOfAlice.Combat
{
    public class Health : MonoBehaviour
    {
        [Header("Health Settings")]
        public float maxHealth = 100f;
        public float currentHealth;
        
        [Header("Iframes (Invincibility)")]
        public bool isInvincible = false;
        public float hitIframeDuration = 0.5f;
        private float iframeTimer = 0f;

        [Header("Events")]
        public UnityEvent<DamageInfo> onTakeDamage;
        public UnityEvent onDie;

        private void Awake()
        {
            currentHealth = maxHealth;
        }

        private void Update()
        {
            if (iframeTimer > 0)
            {
                iframeTimer -= Time.deltaTime;
                if (iframeTimer <= 0)
                {
                    isInvincible = false;
                }
            }
        }

        public void TakeDamage(DamageInfo damageInfo)
        {
            if (isInvincible || currentHealth <= 0) return;

            currentHealth -= damageInfo.damageAmount;
            onTakeDamage?.Invoke(damageInfo);

            if (currentHealth <= 0)
            {
                currentHealth = 0;
                Die();
            }
            else
            {
                TriggerHitIframes();
            }
        }

        public void TriggerHitIframes()
        {
            SetInvincible(hitIframeDuration);
        }

        public void SetInvincible(float duration)
        {
            isInvincible = true;
            iframeTimer = duration;
        }

        public void Heal(float amount)
        {
            currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        }

        private void Die()
        {
            onDie?.Invoke();
            // Destroy(gameObject) 등의 처리는 여기서 직접 하지 않고 이벤트를 통해 각 엔티티가 처리하도록 위임
        }
    }
}
