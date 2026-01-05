using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace YeetItSpaceEdition.Managers
{
    public class AchievementSystem : MonoBehaviour
    {
        public static AchievementSystem Instance { get; private set; }

        [Header("Toast Notification")]
        [SerializeField] private GameObject toastPanel;
        [SerializeField] private Text toastText;
        [SerializeField] private float toastDuration = 2.0f;

        private HashSet<string> unlockedAchievements = new HashSet<string>();
        private float toastTimer = 0f;
        private bool toastActive = false;

        // Achievement keys
        private const string FIRST_YEET = "FirstYeet";
        private const string OVER_YEET = "OverYeet";
        private const string AIR_JORDAN = "AirJordan";
        private const string MISSED_EVERYTHING = "MissedEverything";
        private const string BEAT_SPACE = "BeatSpace";

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadAchievements();
        }

        private void Start()
        {
            if (toastPanel != null)
            {
                toastPanel.SetActive(false);
            }
        }

        private void Update()
        {
            if (toastActive)
            {
                toastTimer -= Time.deltaTime;
                if (toastTimer <= 0)
                {
                    HideToast();
                }
            }
        }

        private void LoadAchievements()
        {
            string saved = PlayerPrefs.GetString("Achievements", "");
            if (!string.IsNullOrEmpty(saved))
            {
                string[] achievements = saved.Split(',');
                foreach (string ach in achievements)
                {
                    if (!string.IsNullOrEmpty(ach))
                    {
                        unlockedAchievements.Add(ach);
                    }
                }
            }
        }

        private void SaveAchievements()
        {
            string toSave = string.Join(",", unlockedAchievements);
            PlayerPrefs.SetString("Achievements", toSave);
            PlayerPrefs.Save();
        }

        private void UnlockAchievement(string achievementKey, string achievementName)
        {
            if (unlockedAchievements.Contains(achievementKey))
                return;

            unlockedAchievements.Add(achievementKey);
            SaveAchievements();
            ShowToast($"ACHIEVEMENT UNLOCKED!\n{achievementName}");
        }

        public void CheckFlightAchievements(float distance, float height, float airtime)
        {
            // First Yeet
            if (!unlockedAchievements.Contains(FIRST_YEET))
            {
                UnlockAchievement(FIRST_YEET, "FIRST YEET");
            }

            // Over Yeet (distance > 800m)
            if (distance > 800f && !unlockedAchievements.Contains(OVER_YEET))
            {
                UnlockAchievement(OVER_YEET, "OVER YEET");
            }

            // Air Jordan (airtime > 5s)
            if (airtime > 5f && !unlockedAchievements.Contains(AIR_JORDAN))
            {
                UnlockAchievement(AIR_JORDAN, "AIR JORDAN");
            }
        }

        public void CheckLevelResult(bool won)
        {
            // Missed Everything (fail a level)
            if (!won && !unlockedAchievements.Contains(MISSED_EVERYTHING))
            {
                UnlockAchievement(MISSED_EVERYTHING, "MISSED EVERYTHING");
            }
        }

        public void UnlockBeatSpace()
        {
            if (!unlockedAchievements.Contains(BEAT_SPACE))
            {
                UnlockAchievement(BEAT_SPACE, "BEAT SPACE");
            }
        }

        private void ShowToast(string message)
        {
            if (toastPanel == null || toastText == null) return;

            toastText.text = message;
            toastPanel.SetActive(true);
            toastTimer = toastDuration;
            toastActive = true;
        }

        private void HideToast()
        {
            if (toastPanel != null)
            {
                toastPanel.SetActive(false);
            }
            toastActive = false;
        }

        public string GetAchievementSummary()
        {
            List<string> achievementNames = new List<string>();

            if (unlockedAchievements.Contains(FIRST_YEET))
                achievementNames.Add("FIRST YEET");
            if (unlockedAchievements.Contains(OVER_YEET))
                achievementNames.Add("OVER YEET");
            if (unlockedAchievements.Contains(AIR_JORDAN))
                achievementNames.Add("AIR JORDAN");
            if (unlockedAchievements.Contains(MISSED_EVERYTHING))
                achievementNames.Add("MISSED EVERYTHING");
            if (unlockedAchievements.Contains(BEAT_SPACE))
                achievementNames.Add("BEAT SPACE");

            if (achievementNames.Count == 0)
            {
                return "NO ACHIEVEMENTS YET";
            }

            return "ACHIEVEMENTS:\n" + string.Join("\n", achievementNames);
        }

        public int GetAchievementCount()
        {
            return unlockedAchievements.Count;
        }
    }
}
