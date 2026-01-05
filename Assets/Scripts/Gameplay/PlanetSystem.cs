using UnityEngine;
using YeetItSpaceEdition.Data;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.Gameplay
{
    public class PlanetSystem : MonoBehaviour
    {
        [Header("Visual Elements")]
        [SerializeField] private SpriteRenderer backgroundRenderer;
        [SerializeField] private Camera mainCamera;

        private PlanetData currentPlanet;

        private void Start()
        {
            if (mainCamera == null)
            {
                mainCamera = Camera.main;
            }
        }

        private void Update()
        {
            UpdatePlanetVisuals();
        }

        private void UpdatePlanetVisuals()
        {
            if (GameManager.Instance == null) return;

            PlanetData planet = GameManager.Instance.CurrentPlanet;
            if (planet == null || planet == currentPlanet) return;

            currentPlanet = planet;
            ApplyPlanetVisuals(planet);
        }

        private void ApplyPlanetVisuals(PlanetData planet)
        {
            // Update background sprite
            if (backgroundRenderer != null && planet.background != null)
            {
                backgroundRenderer.sprite = planet.background;
            }

            // Update sky color
            if (mainCamera != null)
            {
                mainCamera.backgroundColor = planet.skyColor;
            }
        }

        public bool CheckTargetZoneHit(Vector2 position, PlanetData planet)
        {
            if (planet.goalType != GoalType.TargetZone) return false;

            float distance = Vector2.Distance(position, planet.targetZonePosition);
            return distance <= planet.targetZoneRadius;
        }

        private void OnDrawGizmos()
        {
            if (GameManager.Instance != null && GameManager.Instance.CurrentPlanet != null)
            {
                PlanetData planet = GameManager.Instance.CurrentPlanet;
                if (planet.goalType == GoalType.TargetZone)
                {
                    Gizmos.color = Color.green;
                    Gizmos.DrawWireSphere(planet.targetZonePosition, planet.targetZoneRadius);
                }
            }
        }
    }
}
