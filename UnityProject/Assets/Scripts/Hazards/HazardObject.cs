using UnityEngine;

namespace OneRule.Core
{
    [RequireComponent(typeof(SpriteRenderer))]
    [RequireComponent(typeof(Collider2D))]
    public class HazardObject : MonoBehaviour
    {
        public enum HazardShape
        {
            Circle,
            Square,
            Triangle
        }

        public enum MovementPattern
        {
            Static,
            Linear,
            Circular,
            Bouncing,
            Zigzag,
            Random
        }

        [Header("Hazard Properties")]
        [SerializeField] private HazardShape shape = HazardShape.Circle;
        [SerializeField] private MovementPattern movementPattern = MovementPattern.Linear;
        [SerializeField] private float moveSpeed = 2f;
        [SerializeField] private Color hazardColor = Color.red;

        private SpriteRenderer spriteRenderer;
        private Vector2 direction;
        private Vector2 startPosition;
        private float lifetime = 0f;
        private float maxLifetime = 15f;
        private bool isActive = true;
        private float spawnTime;

        // For object pooling
        public bool IsActive => isActive;

        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
            startPosition = transform.position;
        }

        private void Update()
        {
            if (!isActive) return;

            lifetime += Time.deltaTime;

            // Despawn if out of bounds or too old
            if (lifetime > maxLifetime || IsOutOfBounds())
            {
                Despawn();
                return;
            }

            // Move based on pattern
            MoveHazard();
        }

        private void MoveHazard()
        {
            switch (movementPattern)
            {
                case MovementPattern.Static:
                    // Don't move
                    break;

                case MovementPattern.Linear:
                    transform.Translate(direction * moveSpeed * Time.deltaTime);
                    break;

                case MovementPattern.Circular:
                    float radius = 2f;
                    float angle = lifetime * moveSpeed;
                    Vector2 offset = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                    transform.position = startPosition + offset;
                    break;

                case MovementPattern.Bouncing:
                    transform.Translate(direction * moveSpeed * Time.deltaTime);
                    // Bounce off edges
                    Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
                    if (viewportPos.x <= 0.05f || viewportPos.x >= 0.95f)
                        direction.x *= -1;
                    if (viewportPos.y <= 0.05f || viewportPos.y >= 0.95f)
                        direction.y *= -1;
                    break;

                case MovementPattern.Zigzag:
                    float zigzagAngle = Mathf.Sin(lifetime * 3f) * 0.5f;
                    Vector2 zigzagDir = new Vector2(direction.x + zigzagAngle, direction.y);
                    transform.Translate(zigzagDir.normalized * moveSpeed * Time.deltaTime);
                    break;

                case MovementPattern.Random:
                    if (lifetime % 1f < Time.deltaTime)
                    {
                        direction = Random.insideUnitCircle.normalized;
                    }
                    transform.Translate(direction * moveSpeed * Time.deltaTime);
                    break;
            }
        }

        public void Initialize(HazardShape newShape, Color color, Vector2 position, Vector2 moveDirection, MovementPattern pattern, float speed, float size)
        {
            shape = newShape;
            hazardColor = color;
            transform.position = position;
            startPosition = position;
            direction = moveDirection.normalized;
            movementPattern = pattern;
            moveSpeed = speed;
            transform.localScale = Vector3.one * size;
            lifetime = 0f;
            isActive = true;
            spawnTime = Time.time;

            // Set visual appearance
            ApplyVisuals();
        }

        private void ApplyVisuals()
        {
            spriteRenderer.color = hazardColor;

            // In Unity, you'd set different sprites here
            // For now, we'll just use the renderer
            // You would assign sprites in the Unity Editor based on shape

            // Example: Load sprite based on shape
            // spriteRenderer.sprite = Resources.Load<Sprite>($"Shapes/{shape}");
        }

        public void Despawn()
        {
            isActive = false;
            gameObject.SetActive(false);
        }

        private bool IsOutOfBounds()
        {
            Vector3 viewportPos = Camera.main.WorldToViewportPoint(transform.position);
            return viewportPos.x < -0.2f || viewportPos.x > 1.2f ||
                   viewportPos.y < -0.2f || viewportPos.y > 1.2f;
        }

        // Public getters
        public HazardShape GetShape() => shape;
        public Color GetColor() => hazardColor;
        public bool IsMoving() => movementPattern != MovementPattern.Static && moveSpeed > 0;
        public float GetSize() => transform.localScale.x;
        public float GetSpawnTime() => spawnTime;
        public float GetSpeed() => moveSpeed;
        public Vector2 GetDirection() => direction;
    }
}
