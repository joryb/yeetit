using UnityEngine;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.Gameplay
{
    public class InputController : MonoBehaviour
    {
        [Header("Slingshot Settings")]
        [SerializeField] private Transform rocketTransform;
        [SerializeField] private LineRenderer trajectoryLine;
        [SerializeField] private float maxDragDistance = 3.0f;
        [SerializeField] private float launchPowerMultiplier = 10.0f;

        private Vector2 dragStartPosition;
        private Vector2 dragCurrentPosition;
        private bool isDragging = false;
        private ProjectileController projectileController;

        private void Start()
        {
            projectileController = GetComponent<ProjectileController>();

            if (trajectoryLine != null)
            {
                trajectoryLine.enabled = false;
            }
        }

        private void Update()
        {
            // Only accept input during Gameplay state
            if (GameManager.Instance == null || GameManager.Instance != null &&
                !GameManager.Instance.gameObject.scene.IsValid())
                return;

            // Don't accept input if projectile is already in flight
            if (projectileController != null && projectileController.IsInFlight)
                return;

            HandleInput();
        }

        private void HandleInput()
        {
            // Handle mouse/touch input
            Vector2 inputPosition = Vector2.zero;
            bool inputDown = false;
            bool inputUp = false;
            bool inputHeld = false;

            // Check for mouse input (for editor testing)
            if (Input.GetMouseButtonDown(0))
            {
                inputDown = true;
                inputPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }
            else if (Input.GetMouseButton(0))
            {
                inputHeld = true;
                inputPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0))
            {
                inputUp = true;
                inputPosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            }

            // Check for touch input (for mobile)
            if (Input.touchCount > 0)
            {
                Touch touch = Input.GetTouch(0);
                inputPosition = Camera.main.ScreenToWorldPoint(touch.position);

                if (touch.phase == TouchPhase.Began)
                {
                    inputDown = true;
                }
                else if (touch.phase == TouchPhase.Moved || touch.phase == TouchPhase.Stationary)
                {
                    inputHeld = true;
                }
                else if (touch.phase == TouchPhase.Ended)
                {
                    inputUp = true;
                }
            }

            // Handle drag start
            if (inputDown)
            {
                // Check if touch started near rocket
                if (rocketTransform != null)
                {
                    float distance = Vector2.Distance(inputPosition, rocketTransform.position);
                    if (distance < 2.0f)
                    {
                        isDragging = true;
                        dragStartPosition = rocketTransform.position;
                        if (trajectoryLine != null)
                        {
                            trajectoryLine.enabled = true;
                        }
                    }
                }
            }

            // Handle dragging
            if (inputHeld && isDragging)
            {
                dragCurrentPosition = inputPosition;

                // Clamp drag distance
                Vector2 dragVector = dragStartPosition - dragCurrentPosition;
                if (dragVector.magnitude > maxDragDistance)
                {
                    dragVector = dragVector.normalized * maxDragDistance;
                    dragCurrentPosition = dragStartPosition - dragVector;
                }

                // Update trajectory line
                UpdateTrajectoryLine();
            }

            // Handle release (launch)
            if (inputUp && isDragging)
            {
                isDragging = false;
                Launch();

                if (trajectoryLine != null)
                {
                    trajectoryLine.enabled = false;
                }
            }
        }

        private void UpdateTrajectoryLine()
        {
            if (trajectoryLine == null || rocketTransform == null) return;

            Vector2 dragVector = dragStartPosition - dragCurrentPosition;
            Vector2 launchDirection = dragVector.normalized;

            trajectoryLine.positionCount = 2;
            trajectoryLine.SetPosition(0, rocketTransform.position);
            trajectoryLine.SetPosition(1, (Vector2)rocketTransform.position + launchDirection * dragVector.magnitude);
        }

        private void Launch()
        {
            if (projectileController == null || rocketTransform == null) return;

            Vector2 dragVector = dragStartPosition - dragCurrentPosition;
            Vector2 launchVelocity = dragVector * launchPowerMultiplier;

            // Apply character strength modifier
            if (GameManager.Instance != null && GameManager.Instance.SelectedCharacter != null)
            {
                launchVelocity *= GameManager.Instance.SelectedCharacter.strength;
            }

            projectileController.Launch(launchVelocity);
        }

        private void OnDrawGizmos()
        {
            if (rocketTransform != null)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawWireSphere(rocketTransform.position, 2.0f);
            }
        }
    }
}
