using UnityEngine;
using System.Collections.Generic;

namespace OneRule.Core
{
    public class ParticleManager : MonoBehaviour
    {
        public static ParticleManager Instance { get; private set; }

        [Header("Particle Prefabs")]
        [SerializeField] private ParticleSystem deathExplosionPrefab;
        [SerializeField] private ParticleSystem ruleChangePrefab;
        [SerializeField] private ParticleSystem trailPrefab;

        private List<ParticleSystem> particlePool = new List<ParticleSystem>();
        private int poolSize = 10;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }

            InitializePool();
        }

        private void InitializePool()
        {
            if (deathExplosionPrefab != null)
            {
                for (int i = 0; i < poolSize; i++)
                {
                    ParticleSystem ps = Instantiate(deathExplosionPrefab, transform);
                    ps.gameObject.SetActive(false);
                    particlePool.Add(ps);
                }
            }
        }

        public void PlayDeathExplosion(Vector3 position, Color color)
        {
            ParticleSystem ps = GetAvailableParticle();
            if (ps != null)
            {
                ps.transform.position = position;
                var main = ps.main;
                main.startColor = color;
                ps.gameObject.SetActive(true);
                ps.Play();

                StartCoroutine(DeactivateAfterPlay(ps));
            }
        }

        public void PlayRuleChangeEffect(Vector3 position)
        {
            if (ruleChangePrefab != null)
            {
                ParticleSystem ps = Instantiate(ruleChangePrefab, position, Quaternion.identity);
                Destroy(ps.gameObject, 2f);
            }
        }

        private ParticleSystem GetAvailableParticle()
        {
            foreach (var ps in particlePool)
            {
                if (!ps.gameObject.activeInHierarchy)
                    return ps;
            }

            // Expand pool if needed
            if (deathExplosionPrefab != null)
            {
                ParticleSystem ps = Instantiate(deathExplosionPrefab, transform);
                ps.gameObject.SetActive(false);
                particlePool.Add(ps);
                return ps;
            }

            return null;
        }

        private System.Collections.IEnumerator DeactivateAfterPlay(ParticleSystem ps)
        {
            yield return new WaitForSeconds(ps.main.duration + ps.main.startLifetime.constantMax);
            ps.gameObject.SetActive(false);
        }
    }
}
