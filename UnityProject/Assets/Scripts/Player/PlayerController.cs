using UnityEngine;
using System.Collections.Generic;

namespace OneRule.Core
{
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(CircleCollider2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 5f;
        [SerializeField] private float smoothTime = 0.1f;
        [SerializeField] private bool constrainToBounds = true;

        [Header("Visual Settings")]
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private ParticleSystem deathParticles;
        [SerializeField] private ParticleSystem trailParticles;

        // Movement
        private Rigidbody2D rb;
        private Vector2 targetPosition;
        private Vector2 velocity = Vector2.zero;
        private Vector2 lastPosition;
        private Vector2 movementDirection;

        // Input
        private bool isTouching;
        private bool wasTappedThisFrame;
        private Vector2 touchPosition;
        private float lastTapTime;

        // State
        private MovementRestriction currentRestriction = MovementRestriction.None;
        private InputMode currentInputMode = InputMode.Normal;
        private bool controlsInverted;
        private bool horizontalInverted;
        private Color playerColor = Color.white;
        private float currentSpeed;

        // Collision tracking
        private List<Collider2D> touchingObjects = new List<Collider2D>();
        private Collider2D lastTouchedObject;

        public enum MovementRestriction
        {
            None,
            HorizontalOnly,
            VerticalOnly,
            DiagonalOnly
        }

        public enum InputMode
        {
            Normal,
            HoldToMove,
            ReleaseToMove
        }

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeRotation;

            if (spriteRenderer == null)
                spriteRenderer = GetComponent<SpriteRenderer>();

            lastPosition = transform.position;
        }

        private void Update()
        {
            HandleInput();
            CalculateMovementDirection();
            wasTappedThisFrame = false;
        }

        private void FixedUpdate()
        {
            if (ShouldMove())
            {
                MovePlayer();
            }
        }

        private void HandleInput()
        {
            // Mobile touch input
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);

                if (touch.phase == TouchPhase.Began)
                {
                    wasTappedThisFrame = true;
                    lastTapTime = Time.time;
                }

                if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary || touch.phase == TouchPhase.Began)
                {
                    isTouching = true;
                    touchPosition = Camera.main.ScreenToWorldPoint(touch.position);
                }
                else if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    isTouching = false;
                }
            }
            // Mouse input for testing
            else if (Input.GetMouseButton(0))
            {
                if (Input.GetMouseButtonDown(0))
                {
                    wasTappedThisFrame = true;
                    lastTapTime = Time.time;
                }

                isTouching = true;
                touchPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }
            else
            {
                isTouching = false;
            }
        }

        private bool ShouldMove()
        {
            switch (currentInputMode)
            {
                case InputMode.HoldToMove:
                    return isTouching;
                case InputMode.ReleaseToMove:
                    return !isTouching;
                case InputMode.Normal:
                default:
                    return isTouching;
            }
        }

        private void MovePlayer()
        {
            if (!isTouching && currentInputMode == InputMode.Normal)
                return;

            Vector2 targetPos = touchPosition;

            // Apply control inversions
            if (controlsInverted)
            {
                Vector2 offset = targetPos - (Vector2)transform.position;
                targetPos = (Vector2)transform.position - offset;
            }
            else if (horizontalInverted)
            {
                float offsetX = targetPos.x - transform.position.x;
                targetPos = new Vector2(transform.position.x - offsetX, targetPos.y);
            }

            // Apply movement restrictions
            switch (currentRestriction)
            {
                case MovementRestriction.HorizontalOnly:
                    targetPos.y = transform.position.y;
                    break;
                case MovementRestriction.VerticalOnly:
                    targetPos.x = transform.position.x;
                    break;
            }

            // Constrain to bounds
            if (constrainToBounds)
            {
                Vector3 viewportPos = Camera.main.WorldToViewportPoint(targetPos);
                viewportPos.x = Mathf.Clamp(viewportPos.x, 0.05f, 0.95f);
                viewportPos.y = Mathf.Clamp(viewportPos.y, 0.05f, 0.95f);
                targetPos = Camera.main.ViewportToWorldPoint(viewportPos);
            }

            // Smooth movement
            Vector2 smoothPos = Vector2.SmoothDamp(rb.position, targetPos, ref velocity, smoothTime, moveSpeed);
            rb.MovePosition(smoothPos);
        }

        private void CalculateMovementDirection()
        {
            Vector2 currentPos = transform.position;
            movementDirection = (currentPos - lastPosition) / Time.deltaTime;
            currentSpeed = movementDirection.magnitude;
            lastPosition = currentPos;
        }

        // Public API for rules
        public void ResetPlayer()
        {
            transform.position = Vector3.zero;
            rb.velocity = Vector2.zero;
            velocity = Vector2.zero;
            touchingObjects.Clear();
            SetPlayerColor(Color.white);
            currentRestriction = MovementRestriction.None;
            currentInputMode = InputMode.Normal;
            controlsInverted = false;
            horizontalInverted = false;
        }

        public void SetMovementRestriction(MovementRestriction restriction)
        {
            currentRestriction = restriction;
        }

        public void SetInputMode(InputMode mode)
        {
            currentInputMode = mode;
        }

        public void SetControlInversion(bool inverted)
        {
            controlsInverted = inverted;
        }

        public void SetHorizontalInversion(bool inverted)
        {
            horizontalInverted = inverted;
        }

        public void SetPlayerColor(Color color)
        {
            playerColor = color;
            if (spriteRenderer != null)
                spriteRenderer.color = color;
        }

        public void SetRandomColor()
        {
            Color[] colors = { Color.red, Color.blue, Color.green, Color.yellow, Color.cyan, Color.magenta };
            SetPlayerColor(colors[Random.Range(0, colors.Length)]);
        }

        public Color GetPlayerColor()
        {
            return playerColor;
        }

        public bool IsScreenTouched()
        {
            return isTouching;
        }

        public bool WasTappedThisFrame()
        {
            return wasTappedThisFrame;
        }

        public Vector2 GetMovementDirection()
        {
            return movementDirection;
        }

        public float GetCurrentSpeed()
        {
            return currentSpeed;
        }

        // Collision detection
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Hazard"))
            {
                if (!touchingObjects.Contains(other))
                {
                    touchingObjects.Add(other);
                    lastTouchedObject = other;
                }
            }
        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (touchingObjects.Contains(other))
            {
                touchingObjects.Remove(other);
            }
        }

        public bool IsTouchingAnyObject()
        {
            touchingObjects.RemoveAll(obj => obj == null);
            return touchingObjects.Count > 0;
        }

        public bool IsTouchingColor(Color color, float tolerance = 0.1f)
        {
            touchingObjects.RemoveAll(obj => obj == null);

            foreach (var obj in touchingObjects)
            {
                HazardObject hazard = obj.GetComponent<HazardObject>();
                if (hazard != null)
                {
                    Color objColor = hazard.GetColor();
                    if (ColorsMatch(objColor, color, tolerance))
                        return true;
                }
            }
            return false;
        }

        public Color? GetCurrentTouchedColor()
        {
            if (lastTouchedObject != null && touchingObjects.Contains(lastTouchedObject))
            {
                HazardObject hazard = lastTouchedObject.GetComponent<HazardObject>();
                if (hazard != null)
                    return hazard.GetColor();
            }
            return null;
        }

        public HazardObject.HazardShape? GetTouchedObjectShape()
        {
            if (lastTouchedObject != null && touchingObjects.Contains(lastTouchedObject))
            {
                HazardObject hazard = lastTouchedObject.GetComponent<HazardObject>();
                if (hazard != null)
                    return hazard.GetShape();
            }
            return null;
        }

        public bool IsTouchingLargestObject(HazardSpawner spawner)
        {
            if (!IsTouchingAnyObject()) return false;

            HazardObject largest = spawner.GetLargestHazard();
            if (largest == null) return false;

            foreach (var obj in touchingObjects)
            {
                if (obj != null && obj.gameObject == largest.gameObject)
                    return true;
            }
            return false;
        }

        public bool IsTouchingSmallestObject(HazardSpawner spawner)
        {
            if (!IsTouchingAnyObject()) return false;

            HazardObject smallest = spawner.GetSmallestHazard();
            if (smallest == null) return false;

            foreach (var obj in touchingObjects)
            {
                if (obj != null && obj.gameObject == smallest.gameObject)
                    return true;
            }
            return false;
        }

        public bool IsTouchingMovingObject()
        {
            touchingObjects.RemoveAll(obj => obj == null);

            foreach (var obj in touchingObjects)
            {
                HazardObject hazard = obj.GetComponent<HazardObject>();
                if (hazard != null && hazard.IsMoving())
                    return true;
            }
            return false;
        }

        public bool IsTouchingStaticObject()
        {
            touchingObjects.RemoveAll(obj => obj == null);

            foreach (var obj in touchingObjects)
            {
                HazardObject hazard = obj.GetComponent<HazardObject>();
                if (hazard != null && !hazard.IsMoving())
                    return true;
            }
            return false;
        }

        private bool ColorsMatch(Color a, Color b, float tolerance)
        {
            return Mathf.Abs(a.r - b.r) < tolerance &&
                   Mathf.Abs(a.g - b.g) < tolerance &&
                   Mathf.Abs(a.b - b.b) < tolerance;
        }

        public void TriggerDeathEffect()
        {
            if (deathParticles != null)
            {
                deathParticles.Play();
            }

            // Flash effect
            if (spriteRenderer != null)
            {
                StartCoroutine(DeathFlash());
            }
        }

        private System.Collections.IEnumerator DeathFlash()
        {
            for (int i = 0; i < 3; i++)
            {
                spriteRenderer.enabled = false;
                yield return new WaitForSeconds(0.1f);
                spriteRenderer.enabled = true;
                yield return new WaitForSeconds(0.1f);
            }
        }
    }
}
