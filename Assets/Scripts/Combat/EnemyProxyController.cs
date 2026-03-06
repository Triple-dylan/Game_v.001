using System.Collections;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class EnemyProxyController : MonoBehaviour
    {
        [SerializeField] private Renderer[] flashRenderers;

        private int maxHealth;
        private int currentHealth;

        public int CurrentHealth => currentHealth;

        public void Initialize(int maxHealth)
        {
            this.maxHealth = Mathf.Max(1, maxHealth);
            currentHealth = this.maxHealth;
        }

        public bool ApplyHit(int damage)
        {
            currentHealth = Mathf.Max(0, currentHealth - Mathf.Max(0, damage));
            return currentHealth <= 0;
        }

        public void Heal(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            int cap = Mathf.Max(1, maxHealth);
            currentHealth = Mathf.Min(cap, currentHealth + amount);
        }

        public void FlashHit(float seconds)
        {
            StartCoroutine(FlashRoutine(seconds));
        }

        private IEnumerator FlashRoutine(float seconds)
        {
            Color[] originalColors = new Color[flashRenderers.Length];
            for (int i = 0; i < flashRenderers.Length; i++)
            {
                Renderer rendererTarget = flashRenderers[i];
                if (rendererTarget == null || rendererTarget.material == null)
                {
                    continue;
                }

                if (rendererTarget.material.HasProperty("_BaseColor"))
                {
                    originalColors[i] = rendererTarget.material.GetColor("_BaseColor");
                    rendererTarget.material.SetColor("_BaseColor", Color.white);
                }
                else if (rendererTarget.material.HasProperty("_Color"))
                {
                    originalColors[i] = rendererTarget.material.color;
                    rendererTarget.material.color = Color.white;
                }
            }

            yield return new WaitForSeconds(seconds);

            for (int i = 0; i < flashRenderers.Length; i++)
            {
                Renderer rendererTarget = flashRenderers[i];
                if (rendererTarget == null || rendererTarget.material == null)
                {
                    continue;
                }

                if (rendererTarget.material.HasProperty("_BaseColor"))
                {
                    rendererTarget.material.SetColor("_BaseColor", originalColors[i]);
                }
                else if (rendererTarget.material.HasProperty("_Color"))
                {
                    rendererTarget.material.color = originalColors[i];
                }
            }
        }
    }
}
