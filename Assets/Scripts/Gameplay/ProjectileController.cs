using UnityEngine;
using YeetItSpaceEdition.Data;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class ProjectileController : MonoBehaviour
    {
        [Header("Flight Settings")]
        [SerializeField] private float groundLevel = -5.0f;
        [SerializeField] private float minVelocityThreshold = 0.1f;

        private Rigidbody2D rb;
        private Vector2 startPosition;
        private bool isInFlight = false;

        // Stats tracking
        private float maxDistance = 0f;
        private float maxHeight = 0f;
        private float airtime = 0f;
        private Vector2 windForce;

        public bool IsInFlight => isInFlight;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.isKinematic = true;
            startPosition = transform.position;
        }

        public void Launch(Vector2 velocity)
        {
            if (GameManager.Instance == null) return;

            PlanetData planet = GameManager.Instance.CurrentPlanet;
            if (planet == null) return;

            // Reset position
            transform.position = startPosition;

            // Apply physics properties
            rb.isKinematic = false;
            rb.gravityScale = planet.gravity;
            rb.velocity = velocity;

            // Calculate wind force
            float windVariance = Random.Range(-planet.windStrength, planet.windStrength);

            // Apply intelligence modifier to reduce wind effect
            if (GameManager.Instance.SelectedCharacter != null)
            {
                float intelligence = GameManager.Instance.SelectedCharacter.intelligence;
                windVariance *= (1 - intelligence * 0.4f);
            }

            windForce = new Vector2(windVariance, 0);

            // Reset tracking
            maxDistance = 0f;
            maxHeight = 0f;
            airtime = 0f;
            isInFlight = true;
        }

        private void FixedUpdate()
        {
            if (!isInFlight) return;

            if (GameManager.Instance == null || GameManager.Instance.CurrentPlanet == null)
                return;

            PlanetData planet = GameManager.Instance.CurrentPlanet;
            CharacterData character = GameManager.Instance.SelectedCharacter;

            // Apply drag
            float effectiveDrag = planet.drag;
            if (character != null)
            {
                // Stamina reduces drag effect
                float dragPenalty = 0.3f;
                effectiveDrag = planet.drag + (1 - character.stamina) * dragPenalty;
            }

            rb.velocity *= (1 - effectiveDrag * Time.fixedDeltaTime);

            // Apply wind force
            rb.AddForce(windForce, ForceMode2D.Force);

            // Track stats
            airtime += Time.fixedDeltaTime;

            float currentDistance = transform.position.x - startPosition.x;
            if (currentDistance > maxDistance)
            {
                maxDistance = currentDistance;
            }

            float currentHeight = transform.position.y - startPosition.y;
            if (currentHeight > maxHeight)
            {
                maxHeight = currentHeight;
            }

            // Check if landed or stopped
            bool hasLanded = transform.position.y <= groundLevel;
            bool hasStopped = rb.velocity.magnitude < minVelocityThreshold && airtime > 1.0f;

            if (hasLanded || hasStopped)
            {
                EndFlight();
            }
        }

        private void EndFlight()
        {
            isInFlight = false;
            rb.velocity = Vector2.zero;
            rb.isKinematic = true;

            // Record attempt with GameManager
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RecordAttempt(maxDistance, maxHeight, airtime);
            }

            // Check achievements
            if (AchievementSystem.Instance != null)
            {
                AchievementSystem.Instance.CheckFlightAchievements(maxDistance, maxHeight, airtime);
            }

            // Reset position for next attempt
            transform.position = startPosition;
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Ground"))
            {
                EndFlight();
            }
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(new Vector3(-100, groundLevel, 0), new Vector3(100, groundLevel, 0));
        }
    }
}
