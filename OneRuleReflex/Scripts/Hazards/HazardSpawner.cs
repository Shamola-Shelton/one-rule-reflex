using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace OneRule.Core
{
    public class HazardSpawner : MonoBehaviour
    {
        [Header("Spawning Settings")]
        [SerializeField] private GameObject hazardPrefab;
        [SerializeField] private float baseSpawnRate = 1.5f;
        [SerializeField] private int maxActiveHazards = 15;
        [SerializeField] private float minSpawnRate = 0.3f;

        [Header("Hazard Properties")]
        [SerializeField] private float minSize = 0.5f;
        [SerializeField] private float maxSize = 2f;
        [SerializeField] private float minSpeed = 1f;
        [SerializeField] private float maxSpeed = 4f;

        [Header("Object Pool")]
        [SerializeField] private int poolSize = 30;

        private List<HazardObject> hazardPool = new List<HazardObject>();
        private List<HazardObject> activeHazards = new List<HazardObject>();
        private float spawnTimer = 0f;
        private float currentSpawnRate;
        private bool isSpawning = false;
        private Color requiredSafeZoneColor = Color.clear;
        private bool hasSafeZoneRequirement = false;

        private void Start()
        {
            InitializePool();
            currentSpawnRate = baseSpawnRate;
        }

        private void Update()
        {
            if (!isSpawning) return;

            spawnTimer += Time.deltaTime;

            if (spawnTimer >= currentSpawnRate && activeHazards.Count < maxActiveHazards)
            {
                SpawnHazard();
                spawnTimer = 0f;
            }
        }

        private void InitializePool()
        {
            for (int i = 0; i < poolSize; i++)
            {
                GameObject obj = Instantiate(hazardPrefab, transform);
                obj.SetActive(false);
                obj.tag = "Hazard";

                HazardObject hazard = obj.GetComponent<HazardObject>();
                if (hazard == null)
                    hazard = obj.AddComponent<HazardObject>();

                hazardPool.Add(hazard);
            }
        }

        public void StartSpawning()
        {
            isSpawning = true;
            spawnTimer = 0f;
        }

        public void StopSpawning()
        {
            isSpawning = false;
        }

        public void ClearAllHazards()
        {
            foreach (var hazard in activeHazards)
            {
                if (hazard != null)
                    hazard.Despawn();
            }
            activeHazards.Clear();
        }

        private void SpawnHazard()
        {
            HazardObject hazard = GetPooledHazard();
            if (hazard == null) return;

            // Random properties
            HazardObject.HazardShape shape = (HazardObject.HazardShape)Random.Range(0, 3);
            Color color = GetRandomColor();
            Vector2 position = GetRandomSpawnPosition();
            Vector2 direction = GetRandomDirection();
            HazardObject.MovementPattern pattern = GetRandomMovementPattern();
            float speed = Random.Range(minSpeed, maxSpeed);
            float size = Random.Range(minSize, maxSize);

            // Ensure safe zone spawning if required
            if (hasSafeZoneRequirement && Random.value < 0.3f)
            {
                color = requiredSafeZoneColor;
            }

            hazard.gameObject.SetActive(true);
            hazard.Initialize(shape, color, position, direction, pattern, speed, size);
            activeHazards.Add(hazard);
        }

        private HazardObject GetPooledHazard()
        {
            // Clean up null references
            activeHazards.RemoveAll(h => h == null || !h.IsActive);

            foreach (var hazard in hazardPool)
            {
                if (!hazard.IsActive)
                    return hazard;
            }

            // Expand pool if needed
            if (hazardPool.Count < poolSize * 2)
            {
                GameObject obj = Instantiate(hazardPrefab, transform);
                obj.SetActive(false);
                obj.tag = "Hazard";

                HazardObject hazard = obj.GetComponent<HazardObject>();
                if (hazard == null)
                    hazard = obj.AddComponent<HazardObject>();

                hazardPool.Add(hazard);
                return hazard;
            }

            return null;
        }

        private Color GetRandomColor()
        {
            Color[] colors = {
                Color.red,
                Color.blue,
                Color.green,
                Color.yellow,
                new Color(0.5f, 0f, 0.5f), // Purple
                Color.cyan,
                new Color(1f, 0.5f, 0f),   // Orange
                Color.magenta,
                new Color(1f, 0.4f, 0.7f)  // Pink
            };

            return colors[Random.Range(0, colors.Length)];
        }

        private Vector2 GetRandomSpawnPosition()
        {
            // Spawn from edges of screen
            int edge = Random.Range(0, 4);
            Vector2 viewportPos = Vector2.zero;

            switch (edge)
            {
                case 0: // Top
                    viewportPos = new Vector2(Random.Range(0.1f, 0.9f), 1.1f);
                    break;
                case 1: // Bottom
                    viewportPos = new Vector2(Random.Range(0.1f, 0.9f), -0.1f);
                    break;
                case 2: // Left
                    viewportPos = new Vector2(-0.1f, Random.Range(0.1f, 0.9f));
                    break;
                case 3: // Right
                    viewportPos = new Vector2(1.1f, Random.Range(0.1f, 0.9f));
                    break;
            }

            return Camera.main.ViewportToWorldPoint(viewportPos);
        }

        private Vector2 GetRandomDirection()
        {
            // Generally point towards center
            Vector2 center = Camera.main.ViewportToWorldPoint(new Vector2(0.5f, 0.5f));
            Vector2 randomOffset = Random.insideUnitCircle * 2f;
            return ((Vector2)center + randomOffset).normalized;
        }

        private HazardObject.MovementPattern GetRandomMovementPattern()
        {
            // Weighted random selection
            float rand = Random.value;

            if (rand < 0.15f) return HazardObject.MovementPattern.Static;
            if (rand < 0.50f) return HazardObject.MovementPattern.Linear;
            if (rand < 0.70f) return HazardObject.MovementPattern.Bouncing;
            if (rand < 0.85f) return HazardObject.MovementPattern.Circular;
            if (rand < 0.95f) return HazardObject.MovementPattern.Zigzag;
            return HazardObject.MovementPattern.Random;
        }

        public void IncreaseDifficulty(int rulesSurvived)
        {
            // Gradually increase spawn rate and hazard speed
            float difficultyMultiplier = 1f + (rulesSurvived * 0.05f);

            currentSpawnRate = Mathf.Max(baseSpawnRate / difficultyMultiplier, minSpawnRate);
            maxSpeed = Mathf.Min(maxSpeed * 1.02f, 10f);
            maxActiveHazards = Mathf.Min(15 + (rulesSurvived / 3), 30);
        }

        public void SetRequiredSafeZoneColor(Color color)
        {
            requiredSafeZoneColor = color;
            hasSafeZoneRequirement = true;
        }

        public void ClearSafeZoneRequirement()
        {
            hasSafeZoneRequirement = false;
        }

        // Query methods for rules
        public HazardObject GetLargestHazard()
        {
            activeHazards.RemoveAll(h => h == null || !h.IsActive);

            if (activeHazards.Count == 0) return null;

            return activeHazards.OrderByDescending(h => h.GetSize()).FirstOrDefault();
        }

        public HazardObject GetSmallestHazard()
        {
            activeHazards.RemoveAll(h => h == null || !h.IsActive);

            if (activeHazards.Count == 0) return null;

            return activeHazards.OrderBy(h => h.GetSize()).FirstOrDefault();
        }

        public HazardObject GetOldestHazard()
        {
            activeHazards.RemoveAll(h => h == null || !h.IsActive);

            if (activeHazards.Count == 0) return null;

            return activeHazards.OrderBy(h => h.GetSpawnTime()).FirstOrDefault();
        }

        public HazardObject GetNewestHazard()
        {
            activeHazards.RemoveAll(h => h == null || !h.IsActive);

            if (activeHazards.Count == 0) return null;

            return activeHazards.OrderByDescending(h => h.GetSpawnTime()).FirstOrDefault();
        }

        public List<HazardObject> GetAllActiveHazards()
        {
            activeHazards.RemoveAll(h => h == null || !h.IsActive);
            return new List<HazardObject>(activeHazards);
        }
    }
}
