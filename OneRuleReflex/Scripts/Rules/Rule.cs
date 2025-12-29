using UnityEngine;

namespace OneRule.Core
{
    public abstract class Rule
    {
        public string RuleName { get; protected set; }
        public string RuleDescription { get; protected set; }
        public RuleCategory Category { get; protected set; }
        public RuleDifficulty Difficulty { get; protected set; }

        public enum RuleCategory
        {
            ColorBased,
            TouchInput,
            Movement,
            ObjectInteraction,
            ScreenEffects,
            Sensors
        }

        public enum RuleDifficulty
        {
            Easy,
            Medium,
            Hard,
            Expert
        }

        // Called when rule becomes active
        public virtual void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            // Override in specific rules
        }

        // Called when rule ends
        public virtual void OnRuleEnd(PlayerController player, HazardSpawner spawner)
        {
            // Override in specific rules
        }

        // Called every frame to validate if player is following the rule
        // Returns TRUE if player is obeying, FALSE if rule is broken
        public abstract bool ValidateRule(PlayerController player, HazardSpawner spawner);
    }

    // COLOR-BASED RULES
    public class DontTouchColorRule : Rule
    {
        private Color forbiddenColor;

        public DontTouchColorRule(Color color, string colorName)
        {
            forbiddenColor = color;
            RuleName = $"DON'T TOUCH {colorName.ToUpper()}";
            RuleDescription = $"Avoid all {colorName} objects";
            Category = RuleCategory.ColorBased;
            Difficulty = RuleDifficulty.Easy;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            return !player.IsTouchingColor(forbiddenColor);
        }
    }

    public class OnlyTouchColorRule : Rule
    {
        private Color safeColor;

        public OnlyTouchColorRule(Color color, string colorName)
        {
            safeColor = color;
            RuleName = $"ONLY TOUCH {colorName.ToUpper()}";
            RuleDescription = $"All {colorName} objects are safe zones";
            Category = RuleCategory.ColorBased;
            Difficulty = RuleDifficulty.Medium;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            spawner.SetRequiredSafeZoneColor(safeColor);
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            // Must be touching safe color OR not touching anything
            return player.IsTouchingColor(safeColor) || !player.IsTouchingAnyObject();
        }
    }

    public class AvoidBrightColorsRule : Rule
    {
        public AvoidBrightColorsRule()
        {
            RuleName = "AVOID BRIGHT COLORS";
            RuleDescription = "Touch only dark objects";
            Category = RuleCategory.ColorBased;
            Difficulty = RuleDifficulty.Medium;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            Color? touchedColor = player.GetCurrentTouchedColor();
            if (touchedColor.HasValue)
            {
                float brightness = touchedColor.Value.maxColorComponent;
                return brightness < 0.5f; // Dark colors only
            }
            return true; // Not touching anything is safe
        }
    }

    // MOVEMENT-BASED RULES
    public class StayStillRule : Rule
    {
        private Vector3 lastPosition;
        private float tolerance = 0.1f;

        public StayStillRule()
        {
            RuleName = "STAY STILL";
            RuleDescription = "Don't move your finger";
            Category = RuleCategory.Movement;
            Difficulty = RuleDifficulty.Easy;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            lastPosition = player.transform.position;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            Vector3 currentPos = player.transform.position;
            float distance = Vector3.Distance(currentPos, lastPosition);

            if (distance > tolerance)
            {
                return false; // Moved too much
            }

            lastPosition = currentPos;
            return true;
        }
    }

    public class MoveConstantlyRule : Rule
    {
        private Vector3 lastPosition;
        private float minimumSpeed = 0.5f;
        private float checkInterval = 0.2f;
        private float timer = 0f;

        public MoveConstantlyRule()
        {
            RuleName = "KEEP MOVING";
            RuleDescription = "Never stop moving";
            Category = RuleCategory.Movement;
            Difficulty = RuleDifficulty.Medium;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            lastPosition = player.transform.position;
            timer = 0f;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            timer += Time.deltaTime;

            if (timer >= checkInterval)
            {
                Vector3 currentPos = player.transform.position;
                float distance = Vector3.Distance(currentPos, lastPosition);
                float speed = distance / timer;

                lastPosition = currentPos;
                timer = 0f;

                return speed >= minimumSpeed;
            }

            return true;
        }
    }

    public class MoveHorizontallyOnlyRule : Rule
    {
        private float lastY;
        private float tolerance = 0.2f;

        public MoveHorizontallyOnlyRule()
        {
            RuleName = "HORIZONTAL ONLY";
            RuleDescription = "Move left/right only";
            Category = RuleCategory.Movement;
            Difficulty = RuleDifficulty.Medium;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            lastY = player.transform.position.y;
            player.SetMovementRestriction(PlayerController.MovementRestriction.HorizontalOnly);
        }

        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner)
        {
            player.SetMovementRestriction(PlayerController.MovementRestriction.None);
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            float currentY = player.transform.position.y;
            return Mathf.Abs(currentY - lastY) < tolerance;
        }
    }

    public class MoveVerticallyOnlyRule : Rule
    {
        private float lastX;
        private float tolerance = 0.2f;

        public MoveVerticallyOnlyRule()
        {
            RuleName = "VERTICAL ONLY";
            RuleDescription = "Move up/down only";
            Category = RuleCategory.Movement;
            Difficulty = RuleDifficulty.Medium;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            lastX = player.transform.position.x;
            player.SetMovementRestriction(PlayerController.MovementRestriction.VerticalOnly);
        }

        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner)
        {
            player.SetMovementRestriction(PlayerController.MovementRestriction.None);
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            float currentX = player.transform.position.x;
            return Mathf.Abs(currentX - lastX) < tolerance;
        }
    }

    // TOUCH/INPUT RULES
    public class HoldToMoveRule : Rule
    {
        public HoldToMoveRule()
        {
            RuleName = "HOLD TO MOVE";
            RuleDescription = "Keep finger on screen";
            Category = RuleCategory.TouchInput;
            Difficulty = RuleDifficulty.Easy;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            player.SetInputMode(PlayerController.InputMode.HoldToMove);
        }

        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner)
        {
            player.SetInputMode(PlayerController.InputMode.Normal);
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            return player.IsScreenTouched();
        }
    }

    public class ReleaseToMoveRule : Rule
    {
        public ReleaseToMoveRule()
        {
            RuleName = "RELEASE TO MOVE";
            RuleDescription = "Lift finger to move";
            Category = RuleCategory.TouchInput;
            Difficulty = RuleDifficulty.Hard;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            player.SetInputMode(PlayerController.InputMode.ReleaseToMove);
        }

        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner)
        {
            player.SetInputMode(PlayerController.InputMode.Normal);
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            return !player.IsScreenTouched();
        }
    }

    public class NoTappingRule : Rule
    {
        private float lastTapTime = 0f;
        private float cooldown = 0.3f;

        public NoTappingRule()
        {
            RuleName = "NO TAPPING";
            RuleDescription = "Smooth movements only";
            Category = RuleCategory.TouchInput;
            Difficulty = RuleDifficulty.Medium;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            if (player.WasTappedThisFrame())
            {
                float timeSinceLastTap = Time.time - lastTapTime;
                lastTapTime = Time.time;

                return timeSinceLastTap > cooldown;
            }
            return true;
        }
    }

    // OBJECT INTERACTION RULES
    public class AvoidLargestObjectRule : Rule
    {
        public AvoidLargestObjectRule()
        {
            RuleName = "AVOID LARGEST";
            RuleDescription = "Don't touch the biggest object";
            Category = RuleCategory.ObjectInteraction;
            Difficulty = RuleDifficulty.Medium;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            return !player.IsTouchingLargestObject(spawner);
        }
    }

    public class TouchOnlyCirclesRule : Rule
    {
        public TouchOnlyCirclesRule()
        {
            RuleName = "CIRCLES ONLY";
            RuleDescription = "Avoid squares and triangles";
            Category = RuleCategory.ObjectInteraction;
            Difficulty = RuleDifficulty.Easy;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            HazardObject.HazardShape? touchedShape = player.GetTouchedObjectShape();
            if (touchedShape.HasValue)
            {
                return touchedShape.Value == HazardObject.HazardShape.Circle;
            }
            return true;
        }
    }

    public class AvoidMovingObjectsRule : Rule
    {
        public AvoidMovingObjectsRule()
        {
            RuleName = "AVOID MOVING";
            RuleDescription = "Static objects are safe";
            Category = RuleCategory.ObjectInteraction;
            Difficulty = RuleDifficulty.Hard;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            return !player.IsTouchingMovingObject();
        }
    }

    // SCREEN EFFECT RULES
    public class InvertedControlsRule : Rule
    {
        public InvertedControlsRule()
        {
            RuleName = "INVERTED CONTROLS";
            RuleDescription = "Left is right, up is down";
            Category = RuleCategory.ScreenEffects;
            Difficulty = RuleDifficulty.Hard;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            player.SetControlInversion(true);
        }

        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner)
        {
            player.SetControlInversion(false);
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            return true; // Just affects controls, no validation needed
        }
    }

    public class AvoidEdgesRule : Rule
    {
        private float edgeBuffer = 2f;

        public AvoidEdgesRule()
        {
            RuleName = "STAY CENTER";
            RuleDescription = "Avoid screen edges";
            Category = RuleCategory.Movement;
            Difficulty = RuleDifficulty.Medium;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            Vector3 pos = player.transform.position;
            Vector3 screenPos = Camera.main.WorldToViewportPoint(pos);

            return screenPos.x > 0.2f && screenPos.x < 0.8f &&
                   screenPos.y > 0.2f && screenPos.y < 0.8f;
        }
    }
}
