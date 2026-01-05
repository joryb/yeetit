using UnityEngine;
using UnityEngine.UI;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.UI
{
    public class GamePanelUI : MonoBehaviour
    {
        [Header("HUD Elements")]
        [SerializeField] private Text goalText;
        [SerializeField] private Text attemptsText;
        [SerializeField] private Text distanceText;
        [SerializeField] private Text heightText;
        [SerializeField] private Text airtimeText;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Button muteButton;

        private void Start()
        {
            if (muteButton != null)
            {
                muteButton.onClick.AddListener(OnMuteToggle);
                UpdateMuteButton();
            }
        }

        private void OnEnable()
        {
            UpdateHUD();
        }

        private void Update()
        {
            UpdateHUD();
        }

        private void UpdateHUD()
        {
            if (GameManager.Instance == null) return;

            var planet = GameManager.Instance.CurrentPlanet;
            if (planet == null) return;

            // Update goal text
            if (goalText != null)
            {
                goalText.text = planet.GetGoalDescription();
            }

            // Update attempts
            if (attemptsText != null)
            {
                attemptsText.text = $"ATTEMPTS: {GameManager.Instance.AttemptsRemaining}";
            }

            // Update background
            if (backgroundImage != null && planet.background != null)
            {
                backgroundImage.sprite = planet.background;
            }

            // Update live stats (these will be updated by ProjectileController during flight)
            if (distanceText != null)
            {
                distanceText.text = $"DIST: {GameManager.Instance.LastDistance:F0}m";
            }

            if (heightText != null)
            {
                heightText.text = $"HEIGHT: {GameManager.Instance.LastHeight:F0}m";
            }

            if (airtimeText != null)
            {
                airtimeText.text = $"TIME: {GameManager.Instance.LastAirtime:F1}s";
            }
        }

        private void OnMuteToggle()
        {
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.ToggleMute();
                UpdateMuteButton();
            }
        }

        private void UpdateMuteButton()
        {
            if (muteButton != null && AudioManager.Instance != null)
            {
                Text btnText = muteButton.GetComponentInChildren<Text>();
                if (btnText != null)
                {
                    btnText.text = AudioManager.Instance.IsMuted ? "UNMUTE" : "MUTE";
                }
            }
        }
    }
}
