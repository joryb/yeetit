using UnityEngine;
using UnityEngine.UI;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.UI
{
    public class WinPanelUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Text titleText;
        [SerializeField] private Text achievementsText;
        [SerializeField] private Text tapToReturnText;

        private float blinkTimer = 0f;
        private float blinkSpeed = 0.5f;

        private void OnEnable()
        {
            UpdateDisplay();
        }

        private void Update()
        {
            // Blink "TAP TO RETURN" text
            if (tapToReturnText != null)
            {
                blinkTimer += Time.deltaTime;
                if (blinkTimer >= blinkSpeed)
                {
                    blinkTimer = 0f;
                    tapToReturnText.enabled = !tapToReturnText.enabled;
                }
            }

            // Detect tap to return to title
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                OnTapToReturn();
            }
        }

        private void UpdateDisplay()
        {
            if (titleText != null)
            {
                titleText.text = "YOU BEAT SPACE!";
            }

            if (achievementsText != null && AchievementSystem.Instance != null)
            {
                achievementsText.text = AchievementSystem.Instance.GetAchievementSummary();
            }
        }

        private void OnTapToReturn()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.ReturnToTitle();
            }
        }
    }
}
