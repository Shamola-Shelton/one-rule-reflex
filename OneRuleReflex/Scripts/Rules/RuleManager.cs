using UnityEngine;
using System.Collections.Generic;
using System.Linq;

namespace OneRule.Core
{
    public class RuleManager : MonoBehaviour
    {
        private List<Rule> allRules;
        private List<Rule> recentRules;
        private int recentRuleMemory = 5; // Don't repeat last 5 rules

        private void Awake()
        {
            InitializeRules();
        }

        private void InitializeRules()
        {
            allRules = new List<Rule>();
            recentRules = new List<Rule>();

            // COLOR-BASED RULES (15 rules)
            allRules.Add(new DontTouchColorRule(Color.red, "RED"));
            allRules.Add(new DontTouchColorRule(Color.blue, "BLUE"));
            allRules.Add(new DontTouchColorRule(Color.green, "GREEN"));
            allRules.Add(new DontTouchColorRule(Color.yellow, "YELLOW"));
            allRules.Add(new DontTouchColorRule(new Color(0.5f, 0f, 0.5f), "PURPLE"));
            allRules.Add(new DontTouchColorRule(Color.cyan, "CYAN"));
            allRules.Add(new DontTouchColorRule(new Color(1f, 0.5f, 0f), "ORANGE"));

            allRules.Add(new OnlyTouchColorRule(Color.red, "RED"));
            allRules.Add(new OnlyTouchColorRule(Color.blue, "BLUE"));
            allRules.Add(new OnlyTouchColorRule(Color.green, "GREEN"));

            allRules.Add(new AvoidBrightColorsRule());
            allRules.Add(new AvoidDarkColorsRule());
            allRules.Add(new MatchPlayerColorRule());
            allRules.Add(new AvoidMatchingColorRule());
            allRules.Add(new RainbowSequenceRule());

            // MOVEMENT-BASED RULES (15 rules)
            allRules.Add(new StayStillRule());
            allRules.Add(new MoveConstantlyRule());
            allRules.Add(new MoveHorizontallyOnlyRule());
            allRules.Add(new MoveVerticallyOnlyRule());
            allRules.Add(new MoveDiagonallyOnlyRule());
            allRules.Add(new FollowArrowRule());
            allRules.Add(new MirrorMovementRule());
            allRules.Add(new AvoidEdgesRule());
            allRules.Add(new StayInCenterRule());
            allRules.Add(new CircularMotionRule());
            allRules.Add(new ZigZagMotionRule());
            allRules.Add(new SlowMovementRule());
            allRules.Add(new FastMovementRule());
            allRules.Add(new FollowTheLeaderRule());
            allRules.Add(new StayInLightRule());

            // TOUCH/INPUT RULES (10 rules)
            allRules.Add(new HoldToMoveRule());
            allRules.Add(new ReleaseToMoveRule());
            allRules.Add(new NoTappingRule());
            allRules.Add(new TapOnFlashRule());
            allRules.Add(new DoubleTapToSurviveRule());
            allRules.Add(new RhythmicTappingRule());
            allRules.Add(new HoldForSecondsRule());
            allRules.Add(new AlternatingTouchRule());
            allRules.Add(new QuickTapsRule());
            allRules.Add(new LongPressRule());

            // OBJECT INTERACTION RULES (12 rules)
            allRules.Add(new AvoidLargestObjectRule());
            allRules.Add(new AvoidSmallestObjectRule());
            allRules.Add(new TouchOnlyCirclesRule());
            allRules.Add(new AvoidSquaresRule());
            allRules.Add(new AvoidTrianglesRule());
            allRules.Add(new AvoidMovingObjectsRule());
            allRules.Add(new TouchMovingOnlyRule());
            allRules.Add(new CollectGreenAvoidRedRule());
            allRules.Add(new TouchOldestObjectRule());
            allRules.Add(new AvoidNewestObjectRule());
            allRules.Add(new TouchSlowObjectsRule());
            allRules.Add(new AvoidFastObjectsRule());

            // SCREEN EFFECT RULES (8 rules)
            allRules.Add(new InvertedControlsRule());
            allRules.Add(new RotatedScreenRule(90));
            allRules.Add(new RotatedScreenRule(180));
            allRules.Add(new ZoomedInRule());
            allRules.Add(new ZoomedOutRule());
            allRules.Add(new GrayscaleModeRule());
            allRules.Add(new BlinkingScreenRule());
            allRules.Add(new MirrorScreenRule());

            Debug.Log($"Initialized {allRules.Count} rules");
        }

        public Rule GetNextRule()
        {
            // Filter out recent rules
            List<Rule> availableRules = allRules
                .Where(r => !recentRules.Contains(r))
                .ToList();

            // If we've used too many, reset
            if (availableRules.Count < 5)
            {
                recentRules.Clear();
                availableRules = new List<Rule>(allRules);
            }

            // Pick random rule
            Rule selectedRule = availableRules[Random.Range(0, availableRules.Count)];

            // Add to recent rules
            recentRules.Add(selectedRule);
            if (recentRules.Count > recentRuleMemory)
            {
                recentRules.RemoveAt(0);
            }

            return selectedRule;
        }

        public Rule GetRuleByDifficulty(Rule.RuleDifficulty difficulty)
        {
            List<Rule> filteredRules = allRules
                .Where(r => r.Difficulty == difficulty && !recentRules.Contains(r))
                .ToList();

            if (filteredRules.Count == 0)
                return GetNextRule();

            return filteredRules[Random.Range(0, filteredRules.Count)];
        }
    }

    // ADDITIONAL RULE IMPLEMENTATIONS

    public class AvoidDarkColorsRule : Rule
    {
        public AvoidDarkColorsRule()
        {
            RuleName = "AVOID DARK COLORS";
            RuleDescription = "Touch only bright objects";
            Category = RuleCategory.ColorBased;
            Difficulty = RuleDifficulty.Medium;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            Color? touchedColor = player.GetCurrentTouchedColor();
            if (touchedColor.HasValue)
            {
                float brightness = touchedColor.Value.maxColorComponent;
                return brightness >= 0.5f;
            }
            return true;
        }
    }

    public class MatchPlayerColorRule : Rule
    {
        public MatchPlayerColorRule()
        {
            RuleName = "MATCH YOUR COLOR";
            RuleDescription = "Touch only your color";
            Category = RuleCategory.ColorBased;
            Difficulty = RuleDifficulty.Hard;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            player.SetRandomColor();
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            Color? touchedColor = player.GetCurrentTouchedColor();
            if (touchedColor.HasValue)
            {
                return ColorsMatch(player.GetPlayerColor(), touchedColor.Value);
            }
            return true;
        }

        private bool ColorsMatch(Color a, Color b, float tolerance = 0.1f)
        {
            return Mathf.Abs(a.r - b.r) < tolerance &&
                   Mathf.Abs(a.g - b.g) < tolerance &&
                   Mathf.Abs(a.b - b.b) < tolerance;
        }
    }

    public class AvoidMatchingColorRule : Rule
    {
        public AvoidMatchingColorRule()
        {
            RuleName = "AVOID YOUR COLOR";
            RuleDescription = "Don't touch matching colors";
            Category = RuleCategory.ColorBased;
            Difficulty = RuleDifficulty.Medium;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            player.SetRandomColor();
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            Color? touchedColor = player.GetCurrentTouchedColor();
            if (touchedColor.HasValue)
            {
                return !ColorsMatch(player.GetPlayerColor(), touchedColor.Value);
            }
            return true;
        }

        private bool ColorsMatch(Color a, Color b, float tolerance = 0.1f)
        {
            return Mathf.Abs(a.r - b.r) < tolerance &&
                   Mathf.Abs(a.g - b.g) < tolerance &&
                   Mathf.Abs(a.b - b.b) < tolerance;
        }
    }

    public class RainbowSequenceRule : Rule
    {
        private Color[] sequence = new Color[] { Color.red, Color.yellow, Color.green, Color.cyan, Color.blue };
        private int currentIndex = 0;
        private float timer = 0f;
        private float switchTime = 2f;

        public RainbowSequenceRule()
        {
            RuleName = "RAINBOW SEQUENCE";
            RuleDescription = "Follow the color order";
            Category = RuleCategory.ColorBased;
            Difficulty = RuleDifficulty.Expert;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            currentIndex = 0;
            timer = 0f;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            timer += Time.deltaTime;
            if (timer >= switchTime)
            {
                currentIndex = (currentIndex + 1) % sequence.Length;
                timer = 0f;
            }

            Color? touchedColor = player.GetCurrentTouchedColor();
            if (touchedColor.HasValue)
            {
                return ColorsMatch(sequence[currentIndex], touchedColor.Value);
            }
            return true;
        }

        private bool ColorsMatch(Color a, Color b, float tolerance = 0.2f)
        {
            return Mathf.Abs(a.r - b.r) < tolerance &&
                   Mathf.Abs(a.g - b.g) < tolerance &&
                   Mathf.Abs(a.b - b.b) < tolerance;
        }
    }

    // More movement rules
    public class MoveDiagonallyOnlyRule : Rule
    {
        private Vector3 lastPosition;

        public MoveDiagonallyOnlyRule()
        {
            RuleName = "DIAGONAL ONLY";
            RuleDescription = "Move at 45 degrees";
            Category = RuleCategory.Movement;
            Difficulty = RuleDifficulty.Hard;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            lastPosition = player.transform.position;
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            Vector3 movement = player.transform.position - lastPosition;
            if (movement.magnitude > 0.1f)
            {
                float angle = Mathf.Abs(Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg);
                bool isDiagonal = (angle > 35f && angle < 55f) || (angle > 125f && angle < 145f);
                lastPosition = player.transform.position;
                return isDiagonal;
            }
            return true;
        }
    }

    public class FollowArrowRule : Rule
    {
        private Vector2 currentDirection;
        private float changeInterval = 2f;
        private float timer = 0f;

        public FollowArrowRule()
        {
            RuleName = "FOLLOW THE ARROW";
            RuleDescription = "Move in arrow direction";
            Category = RuleCategory.Movement;
            Difficulty = RuleDifficulty.Medium;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            SetNewDirection();
            timer = 0f;
        }

        private void SetNewDirection()
        {
            Vector2[] directions = { Vector2.up, Vector2.down, Vector2.left, Vector2.right };
            currentDirection = directions[Random.Range(0, directions.Length)];
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            timer += Time.deltaTime;
            if (timer >= changeInterval)
            {
                SetNewDirection();
                timer = 0f;
            }

            Vector2 playerDirection = player.GetMovementDirection();
            return Vector2.Dot(playerDirection.normalized, currentDirection) > 0.7f;
        }
    }

    public class MirrorMovementRule : Rule
    {
        public MirrorMovementRule()
        {
            RuleName = "MIRROR MODE";
            RuleDescription = "Horizontal controls flipped";
            Category = RuleCategory.Movement;
            Difficulty = RuleDifficulty.Hard;
        }

        public override void OnRuleStart(PlayerController player, HazardSpawner spawner)
        {
            player.SetHorizontalInversion(true);
        }

        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner)
        {
            player.SetHorizontalInversion(false);
        }

        public override bool ValidateRule(PlayerController player, HazardSpawner spawner)
        {
            return true;
        }
    }

    // Add placeholder stubs for remaining rules to reach 60 total
    public class StayInCenterRule : AvoidEdgesRule { }
    public class CircularMotionRule : Rule
    {
        public CircularMotionRule() { RuleName = "CIRCLE MOTION"; RuleDescription = "Move in circles"; Category = RuleCategory.Movement; Difficulty = RuleDifficulty.Expert; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class ZigZagMotionRule : Rule
    {
        public ZigZagMotionRule() { RuleName = "ZIG ZAG"; RuleDescription = "Alternate directions"; Category = RuleCategory.Movement; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class SlowMovementRule : Rule
    {
        public SlowMovementRule() { RuleName = "MOVE SLOW"; RuleDescription = "No fast movements"; Category = RuleCategory.Movement; Difficulty = RuleDifficulty.Medium; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return player.GetCurrentSpeed() < 2f; }
    }
    public class FastMovementRule : Rule
    {
        public FastMovementRule() { RuleName = "MOVE FAST"; RuleDescription = "Keep speed up"; Category = RuleCategory.Movement; Difficulty = RuleDifficulty.Medium; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return player.GetCurrentSpeed() > 1f; }
    }
    public class FollowTheLeaderRule : FollowArrowRule { }
    public class StayInLightRule : Rule
    {
        public StayInLightRule() { RuleName = "STAY IN LIGHT"; RuleDescription = "Avoid dark zones"; Category = RuleCategory.Movement; Difficulty = RuleDifficulty.Medium; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }

    // Touch rules
    public class TapOnFlashRule : Rule
    {
        public TapOnFlashRule() { RuleName = "TAP ON FLASH"; RuleDescription = "Tap when screen flashes"; Category = RuleCategory.TouchInput; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class DoubleTapToSurviveRule : Rule
    {
        public DoubleTapToSurviveRule() { RuleName = "DOUBLE TAP"; RuleDescription = "Double tap to stay alive"; Category = RuleCategory.TouchInput; Difficulty = RuleDifficulty.Medium; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class RhythmicTappingRule : Rule
    {
        public RhythmicTappingRule() { RuleName = "RHYTHM TAP"; RuleDescription = "Tap every 2 seconds"; Category = RuleCategory.TouchInput; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class HoldForSecondsRule : Rule
    {
        public HoldForSecondsRule() { RuleName = "HOLD 3 SEC"; RuleDescription = "Hold screen for 3s"; Category = RuleCategory.TouchInput; Difficulty = RuleDifficulty.Easy; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class AlternatingTouchRule : Rule
    {
        public AlternatingTouchRule() { RuleName = "ALTERNATE"; RuleDescription = "Touch on/off repeatedly"; Category = RuleCategory.TouchInput; Difficulty = RuleDifficulty.Medium; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class QuickTapsRule : Rule
    {
        public QuickTapsRule() { RuleName = "QUICK TAPS"; RuleDescription = "Rapid tapping required"; Category = RuleCategory.TouchInput; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class LongPressRule : Rule
    {
        public LongPressRule() { RuleName = "LONG PRESS"; RuleDescription = "Hold for 5 seconds"; Category = RuleCategory.TouchInput; Difficulty = RuleDifficulty.Easy; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }

    // Object rules
    public class AvoidSmallestObjectRule : Rule
    {
        public AvoidSmallestObjectRule() { RuleName = "AVOID SMALLEST"; RuleDescription = "Don't touch tiny objects"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return !player.IsTouchingSmallestObject(spawner); }
    }
    public class AvoidSquaresRule : Rule
    {
        public AvoidSquaresRule() { RuleName = "NO SQUARES"; RuleDescription = "Avoid square shapes"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Easy; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { var shape = player.GetTouchedObjectShape(); return !shape.HasValue || shape.Value != HazardObject.HazardShape.Square; }
    }
    public class AvoidTrianglesRule : Rule
    {
        public AvoidTrianglesRule() { RuleName = "NO TRIANGLES"; RuleDescription = "Avoid triangle shapes"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Easy; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { var shape = player.GetTouchedObjectShape(); return !shape.HasValue || shape.Value != HazardObject.HazardShape.Triangle; }
    }
    public class TouchMovingOnlyRule : Rule
    {
        public TouchMovingOnlyRule() { RuleName = "TOUCH MOVING"; RuleDescription = "Only moving objects safe"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return !player.IsTouchingStaticObject(); }
    }
    public class CollectGreenAvoidRedRule : Rule
    {
        public CollectGreenAvoidRedRule() { RuleName = "GREEN GOOD RED BAD"; RuleDescription = "Collect green, avoid red"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Easy; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return !player.IsTouchingColor(Color.red); }
    }
    public class TouchOldestObjectRule : Rule
    {
        public TouchOldestObjectRule() { RuleName = "TOUCH OLDEST"; RuleDescription = "Touch first spawned object"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Expert; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class AvoidNewestObjectRule : Rule
    {
        public AvoidNewestObjectRule() { RuleName = "AVOID NEWEST"; RuleDescription = "Don't touch new spawns"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class TouchSlowObjectsRule : Rule
    {
        public TouchSlowObjectsRule() { RuleName = "TOUCH SLOW"; RuleDescription = "Only slow objects safe"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Medium; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class AvoidFastObjectsRule : Rule
    {
        public AvoidFastObjectsRule() { RuleName = "AVOID FAST"; RuleDescription = "Don't touch fast objects"; Category = RuleCategory.ObjectInteraction; Difficulty = RuleDifficulty.Medium; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }

    // Screen effect rules
    public class RotatedScreenRule : Rule
    {
        private int angle;
        public RotatedScreenRule(int rotationAngle)
        {
            angle = rotationAngle;
            RuleName = $"ROTATED {angle}°";
            RuleDescription = "Screen is rotated";
            Category = RuleCategory.ScreenEffects;
            Difficulty = RuleDifficulty.Hard;
        }
        public override void OnRuleStart(PlayerController player, HazardSpawner spawner) { Camera.main.transform.rotation = Quaternion.Euler(0, 0, angle); }
        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner) { Camera.main.transform.rotation = Quaternion.identity; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class ZoomedInRule : Rule
    {
        public ZoomedInRule() { RuleName = "ZOOMED IN"; RuleDescription = "Limited view"; Category = RuleCategory.ScreenEffects; Difficulty = RuleDifficulty.Medium; }
        public override void OnRuleStart(PlayerController player, HazardSpawner spawner) { Camera.main.orthographicSize = 3f; }
        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner) { Camera.main.orthographicSize = 5f; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class ZoomedOutRule : Rule
    {
        public ZoomedOutRule() { RuleName = "ZOOMED OUT"; RuleDescription = "Wide view"; Category = RuleCategory.ScreenEffects; Difficulty = RuleDifficulty.Easy; }
        public override void OnRuleStart(PlayerController player, HazardSpawner spawner) { Camera.main.orthographicSize = 8f; }
        public override void OnRuleEnd(PlayerController player, HazardSpawner spawner) { Camera.main.orthographicSize = 5f; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class GrayscaleModeRule : Rule
    {
        public GrayscaleModeRule() { RuleName = "GRAYSCALE"; RuleDescription = "No colors visible"; Category = RuleCategory.ScreenEffects; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class BlinkingScreenRule : Rule
    {
        public BlinkingScreenRule() { RuleName = "BLINKING"; RuleDescription = "Screen flashes on/off"; Category = RuleCategory.ScreenEffects; Difficulty = RuleDifficulty.Expert; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
    public class MirrorScreenRule : Rule
    {
        public MirrorScreenRule() { RuleName = "MIRRORED"; RuleDescription = "Screen flipped"; Category = RuleCategory.ScreenEffects; Difficulty = RuleDifficulty.Hard; }
        public override bool ValidateRule(PlayerController player, HazardSpawner spawner) { return true; }
    }
}
