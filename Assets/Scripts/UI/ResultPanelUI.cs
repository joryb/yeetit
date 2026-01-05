using UnityEngine;
using UnityEngine.UI;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.UI
{
    public class ResultPanelUI : MonoBehaviour
    {
        [Header("UI Elements")]
        [SerializeField] private Text resultText;
        [SerializeField] private Text statsText;
        [SerializeField] private Button retryButton;
        [SerializeField] private Button nextButton;

        private void Start()
        {
            if (retryButton != null)
            {
                retryButton.onClick.AddListener(OnRetry);
            }

            if (nextButton != null)
            {
                nextButton.onClick.AddListener(OnNext);
            }
        }

        private void OnEnable()
        {
            UpdateResultDisplay();
        }

        private void UpdateResultDisplay()
        {
            if (GameManager.Instance == null) return;

            bool won = GameManager.Instance.LevelWon;

            // Update result text
            if (resultText != null)
            {
                resultText.text = won ? "WIN!" : "FAIL";
                resultText.color = won ? Color.green : Color.red;
            }

            // Update stats
            if (statsText != null)
            {
                statsText.text = $"DISTANCE: {GameManager.Instance.LastDistance:F0}m\n" +
                                $"HEIGHT: {GameManager.Instance.LastHeight:F0}m\n" +
                                $"AIRTIME: {GameManager.Instance.LastAirtime:F1}s";
            }

            // Show/hide next button based on win
            if (nextButton != null)
            {
                nextButton.gameObject.SetActive(won);
            }

            // Always show retry button
            if (retryButton != null)
            {
                retryButton.gameObject.SetActive(true);
            }
        }

        private void OnRetry()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.RetryLevel();
            }
        }

        private void OnNext()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.NextLevel();
            }
        }
    }
}
