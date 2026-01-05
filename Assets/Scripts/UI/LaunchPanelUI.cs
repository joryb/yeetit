using UnityEngine;
using UnityEngine.UI;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.UI
{
    public class LaunchPanelUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Text tapToStartText;
        [SerializeField] private float blinkSpeed = 0.5f;

        private float blinkTimer = 0f;
        private bool isBlinking = true;

        private void Update()
        {
            // Blink "TAP TO START" text
            if (tapToStartText != null && isBlinking)
            {
                blinkTimer += Time.deltaTime;
                if (blinkTimer >= blinkSpeed)
                {
                    blinkTimer = 0f;
                    tapToStartText.enabled = !tapToStartText.enabled;
                }
            }

            // Detect tap/click to advance
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                OnTapToStart();
            }
        }

        private void OnTapToStart()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ChangeState(GameState.CharacterSelect);
            }
        }

        private void OnEnable()
        {
            isBlinking = true;
            if (tapToStartText != null)
            {
                tapToStartText.enabled = true;
            }
        }
    }
}
