using UnityEngine;

namespace YeetItSpaceEdition.Data
{
    public enum GoalType
    {
        Distance,
        Height,
        Airtime,
        TargetZone
    }

    [CreateAssetMenu(fileName = "NewPlanet", menuName = "YeetIt/Planet Data")]
    public class PlanetData : ScriptableObject
    {
        [Header("Planet Info")]
        public string planetName;
        public Sprite background;
        public Color skyColor = new Color(0.06f, 0.06f, 0.06f);

        [Header("Physics Properties")]
        [Tooltip("Gravity scale multiplier")]
        public float gravity = 1.0f;

        [Tooltip("Atmospheric drag coefficient")]
        public float drag = 0.5f;

        [Tooltip("Wind strength (random variance)")]
        public float windStrength = 0.0f;

        [Header("Win Condition")]
        public GoalType goalType;

        [Tooltip("Distance in meters / Height in meters / Airtime in seconds")]
        public float goalThreshold;

        [Tooltip("Target zone position (for TargetZone goal)")]
        public Vector2 targetZonePosition;

        [Tooltip("Target zone size (for TargetZone goal)")]
        public float targetZoneRadius = 2.0f;

        [Header("Gameplay")]
        public int maxAttempts = 3;

        public string GetGoalDescription()
        {
            switch (goalType)
            {
                case GoalType.Distance:
                    return $"GOAL: REACH {goalThreshold}m";
                case GoalType.Height:
                    return $"GOAL: REACH {goalThreshold}m HIGH";
                case GoalType.Airtime:
                    return $"GOAL: STAY AIRBORNE {goalThreshold}s";
                case GoalType.TargetZone:
                    return "GOAL: LAND IN ZONE";
                default:
                    return "GOAL: UNKNOWN";
            }
        }
    }
}
