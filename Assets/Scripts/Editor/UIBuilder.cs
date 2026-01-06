using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System;
using YeetItSpaceEdition.UI;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.Editor
{
    public class UIBuilder : EditorWindow
    {
        [MenuItem("YeetIt/Build Complete UI")]
        public static void BuildCompleteUI()
        {
            if (!EditorUtility.DisplayDialog("Build UI",
                "This will create all UI panels in the current scene. Continue?",
                "Yes", "Cancel"))
            {
                return;
            }

            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("No Canvas found in scene! Please create a Canvas first.");
                return;
            }

            // Build all panels
            GameObject launchPanel = BuildLaunchPanel(canvas.transform);
            GameObject selectPanel = BuildSelectPanel(canvas.transform);
            GameObject gamePanel = BuildGamePanel(canvas.transform);
            GameObject resultPanel = BuildResultPanel(canvas.transform);
            GameObject winPanel = BuildWinPanel(canvas.transform);
            GameObject achievementToast = BuildAchievementToast(canvas.transform);

            // Find or create GameManager
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm == null)
            {
                GameObject gmObj = new GameObject("GameManager");
                gm = gmObj.AddComponent<GameManager>();
            }

            // Wire up references via SerializedObject
            SerializedObject so = new SerializedObject(gm);
            so.FindProperty("launchPanel").objectReferenceValue = launchPanel.GetComponent<CanvasGroup>();
            so.FindProperty("selectPanel").objectReferenceValue = selectPanel.GetComponent<CanvasGroup>();
            so.FindProperty("gamePanel").objectReferenceValue = gamePanel.GetComponent<CanvasGroup>();
            so.FindProperty("resultPanel").objectReferenceValue = resultPanel.GetComponent<CanvasGroup>();
            so.FindProperty("winPanel").objectReferenceValue = winPanel.GetComponent<CanvasGroup>();
            so.ApplyModifiedProperties();

            Debug.Log("UI Build Complete! All panels created and wired up.");
            EditorUtility.DisplayDialog("Success", "UI panels built successfully!", "OK");
        }

        private static GameObject BuildLaunchPanel(Transform parent)
        {
            GameObject panel = CreatePanel("LaunchPanel", parent);
            SetPanelColor(panel, new Color(0.06f, 0.06f, 0.06f, 1f));

            // Title Text
            GameObject titleObj = CreateText("TitleText", panel.transform, "YEET IT", 32, TextAnchor.MiddleCenter);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchoredPosition = new Vector2(0, 80);
            titleRect.sizeDelta = new Vector2(200, 50);
            titleObj.GetComponent<Text>().color = new Color(0.2f, 0.5f, 1f); // Bright blue

            // Subtitle
            GameObject subtitleObj = CreateText("SubtitleText", panel.transform, "SPACE EDITION", 16, TextAnchor.MiddleCenter);
            RectTransform subtitleRect = subtitleObj.GetComponent<RectTransform>();
            subtitleRect.anchoredPosition = new Vector2(0, 40);
            subtitleRect.sizeDelta = new Vector2(200, 30);
            subtitleObj.GetComponent<Text>().color = new Color(1f, 0.6f, 0.2f); // Orange

            // Tap to Start
            GameObject tapObj = CreateText("TapToStartText", panel.transform, "TAP TO START", 12, TextAnchor.MiddleCenter);
            RectTransform tapRect = tapObj.GetComponent<RectTransform>();
            tapRect.anchoredPosition = new Vector2(0, -80);
            tapRect.sizeDelta = new Vector2(150, 30);

            // Add script and wire references
            LaunchPanelUI script = panel.AddComponent<LaunchPanelUI>();
            SerializedObject so = new SerializedObject(script);
            so.FindProperty("tapToStartText").objectReferenceValue = tapObj.GetComponent<Text>();
            so.ApplyModifiedProperties();

            return panel;
        }

        private static GameObject BuildSelectPanel(Transform parent)
        {
            GameObject panel = CreatePanel("SelectPanel", parent);
            SetPanelColor(panel, new Color(0.08f, 0.08f, 0.08f, 1f));
            panel.GetComponent<CanvasGroup>().alpha = 0;

            // Title
            GameObject titleObj = CreateText("Title", panel.transform, "SELECT CHARACTER", 20, TextAnchor.MiddleCenter);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchoredPosition = new Vector2(0, 150);
            titleRect.sizeDelta = new Vector2(250, 40);

            // Character Portraits (3)
            GameObject[] portraits = new GameObject[3];
            for (int i = 0; i < 3; i++)
            {
                GameObject portraitObj = new GameObject($"CharacterPortrait{i}");
                portraitObj.transform.SetParent(panel.transform, false);
                portraitObj.AddComponent<CanvasRenderer>();
                Image img = portraitObj.AddComponent<Image>();
                img.color = new Color(0.3f, 0.3f, 0.3f);

                RectTransform rect = portraitObj.GetComponent<RectTransform>();
                rect.sizeDelta = new Vector2(60, 60);
                rect.anchoredPosition = new Vector2(-80 + (i * 80), 60);

                portraitObj.AddComponent<Button>();
                portraits[i] = portraitObj;
            }

            // Selection Cursor
            GameObject cursor = new GameObject("SelectionCursor");
            cursor.transform.SetParent(panel.transform, false);
            cursor.AddComponent<CanvasRenderer>();
            Image cursorImg = cursor.AddComponent<Image>();
            cursorImg.color = new Color(1f, 1f, 0f, 0.5f);
            RectTransform cursorRect = cursor.GetComponent<RectTransform>();
            cursorRect.sizeDelta = new Vector2(70, 70);
            cursorRect.anchoredPosition = new Vector2(-80, 60);

            // Character Name
            GameObject nameObj = CreateText("CharacterName", panel.transform, "CHARACTER NAME", 14, TextAnchor.MiddleCenter);
            RectTransform nameRect = nameObj.GetComponent<RectTransform>();
            nameRect.anchoredPosition = new Vector2(0, 0);
            nameRect.sizeDelta = new Vector2(200, 30);

            // Stat Sliders
            GameObject strSlider = CreateSlider("StrengthBar", panel.transform, "STR", new Vector2(0, -30));
            GameObject staSlider = CreateSlider("StaminaBar", panel.transform, "STA", new Vector2(0, -60));
            GameObject intSlider = CreateSlider("IntelligenceBar", panel.transform, "INT", new Vector2(0, -90));

            // Confirm Button
            GameObject confirmBtn = CreateButton("ConfirmButton", panel.transform, "CONFIRM", new Vector2(0, -140));

            // Add script
            CharacterSelectPanelUI script = panel.AddComponent<CharacterSelectPanelUI>();
            SerializedObject so = new SerializedObject(script);

            SerializedProperty portraitsProp = so.FindProperty("characterPortraits");
            portraitsProp.arraySize = 3;
            for (int i = 0; i < 3; i++)
            {
                portraitsProp.GetArrayElementAtIndex(i).objectReferenceValue = portraits[i].GetComponent<Image>();
            }

            so.FindProperty("selectionCursor").objectReferenceValue = cursor;
            so.FindProperty("strengthBar").objectReferenceValue = strSlider.GetComponent<Slider>();
            so.FindProperty("staminaBar").objectReferenceValue = staSlider.GetComponent<Slider>();
            so.FindProperty("intelligenceBar").objectReferenceValue = intSlider.GetComponent<Slider>();
            so.FindProperty("characterNameText").objectReferenceValue = nameObj.GetComponent<Text>();
            so.FindProperty("confirmButton").objectReferenceValue = confirmBtn.GetComponent<Button>();
            so.ApplyModifiedProperties();

            return panel;
        }

        private static GameObject BuildGamePanel(Transform parent)
        {
            GameObject panel = CreatePanel("GamePanel", parent);
            SetPanelColor(panel, new Color(0, 0, 0, 0)); // Transparent
            panel.GetComponent<CanvasGroup>().alpha = 0;

            // Goal Text
            GameObject goalObj = CreateText("GoalText", panel.transform, "GOAL: REACH 500m", 14, TextAnchor.UpperCenter);
            RectTransform goalRect = goalObj.GetComponent<RectTransform>();
            goalRect.anchorMin = new Vector2(0.5f, 1f);
            goalRect.anchorMax = new Vector2(0.5f, 1f);
            goalRect.pivot = new Vector2(0.5f, 1f);
            goalRect.anchoredPosition = new Vector2(0, -10);
            goalRect.sizeDelta = new Vector2(250, 30);

            // Attempts Text
            GameObject attemptsObj = CreateText("AttemptsText", panel.transform, "ATTEMPTS: 3", 12, TextAnchor.UpperLeft);
            RectTransform attemptsRect = attemptsObj.GetComponent<RectTransform>();
            attemptsRect.anchorMin = new Vector2(0, 1);
            attemptsRect.anchorMax = new Vector2(0, 1);
            attemptsRect.pivot = new Vector2(0, 1);
            attemptsRect.anchoredPosition = new Vector2(10, -50);
            attemptsRect.sizeDelta = new Vector2(150, 25);

            // Stats (bottom left)
            GameObject distObj = CreateText("DistanceText", panel.transform, "DIST: 0m", 10, TextAnchor.LowerLeft);
            RectTransform distRect = distObj.GetComponent<RectTransform>();
            distRect.anchorMin = new Vector2(0, 0);
            distRect.anchorMax = new Vector2(0, 0);
            distRect.pivot = new Vector2(0, 0);
            distRect.anchoredPosition = new Vector2(10, 10);
            distRect.sizeDelta = new Vector2(100, 20);

            GameObject heightObj = CreateText("HeightText", panel.transform, "HEIGHT: 0m", 10, TextAnchor.LowerLeft);
            RectTransform heightRect = heightObj.GetComponent<RectTransform>();
            heightRect.anchorMin = new Vector2(0, 0);
            heightRect.anchorMax = new Vector2(0, 0);
            heightRect.pivot = new Vector2(0, 0);
            heightRect.anchoredPosition = new Vector2(10, 35);
            heightRect.sizeDelta = new Vector2(100, 20);

            GameObject timeObj = CreateText("AirtimeText", panel.transform, "TIME: 0.0s", 10, TextAnchor.LowerLeft);
            RectTransform timeRect = timeObj.GetComponent<RectTransform>();
            timeRect.anchorMin = new Vector2(0, 0);
            timeRect.anchorMax = new Vector2(0, 0);
            timeRect.pivot = new Vector2(0, 0);
            timeRect.anchoredPosition = new Vector2(10, 60);
            timeRect.sizeDelta = new Vector2(100, 20);

            // Mute Button
            GameObject muteBtn = CreateButton("MuteButton", panel.transform, "MUTE", new Vector2(-50, 160));

            // Add script
            GamePanelUI script = panel.AddComponent<GamePanelUI>();
            SerializedObject so = new SerializedObject(script);
            so.FindProperty("goalText").objectReferenceValue = goalObj.GetComponent<Text>();
            so.FindProperty("attemptsText").objectReferenceValue = attemptsObj.GetComponent<Text>();
            so.FindProperty("distanceText").objectReferenceValue = distObj.GetComponent<Text>();
            so.FindProperty("heightText").objectReferenceValue = heightObj.GetComponent<Text>();
            so.FindProperty("airtimeText").objectReferenceValue = timeObj.GetComponent<Text>();
            so.FindProperty("muteButton").objectReferenceValue = muteBtn.GetComponent<Button>();
            so.ApplyModifiedProperties();

            return panel;
        }

        private static GameObject BuildResultPanel(Transform parent)
        {
            GameObject panel = CreatePanel("ResultPanel", parent);
            SetPanelColor(panel, new Color(0.1f, 0.1f, 0.1f, 0.95f));
            panel.GetComponent<CanvasGroup>().alpha = 0;

            // Result Text (WIN/FAIL)
            GameObject resultObj = CreateText("ResultText", panel.transform, "WIN!", 32, TextAnchor.MiddleCenter);
            RectTransform resultRect = resultObj.GetComponent<RectTransform>();
            resultRect.anchoredPosition = new Vector2(0, 80);
            resultRect.sizeDelta = new Vector2(200, 50);
            resultObj.GetComponent<Text>().color = Color.green;

            // Stats Text
            GameObject statsObj = CreateText("StatsText", panel.transform, "DISTANCE: 0m\nHEIGHT: 0m\nTIME: 0s", 14, TextAnchor.MiddleCenter);
            RectTransform statsRect = statsObj.GetComponent<RectTransform>();
            statsRect.anchoredPosition = new Vector2(0, 0);
            statsRect.sizeDelta = new Vector2(200, 80);

            // Buttons
            GameObject retryBtn = CreateButton("RetryButton", panel.transform, "RETRY", new Vector2(-50, -80));
            GameObject nextBtn = CreateButton("NextButton", panel.transform, "NEXT", new Vector2(50, -80));

            // Add script
            ResultPanelUI script = panel.AddComponent<ResultPanelUI>();
            SerializedObject so = new SerializedObject(script);
            so.FindProperty("resultText").objectReferenceValue = resultObj.GetComponent<Text>();
            so.FindProperty("statsText").objectReferenceValue = statsObj.GetComponent<Text>();
            so.FindProperty("retryButton").objectReferenceValue = retryBtn.GetComponent<Button>();
            so.FindProperty("nextButton").objectReferenceValue = nextBtn.GetComponent<Button>();
            so.ApplyModifiedProperties();

            return panel;
        }

        private static GameObject BuildWinPanel(Transform parent)
        {
            GameObject panel = CreatePanel("WinPanel", parent);
            SetPanelColor(panel, new Color(0.1f, 0.05f, 0.15f, 1f));
            panel.GetComponent<CanvasGroup>().alpha = 0;

            // Title
            GameObject titleObj = CreateText("TitleText", panel.transform, "YOU BEAT SPACE!", 24, TextAnchor.MiddleCenter);
            RectTransform titleRect = titleObj.GetComponent<RectTransform>();
            titleRect.anchoredPosition = new Vector2(0, 100);
            titleRect.sizeDelta = new Vector2(250, 50);
            titleObj.GetComponent<Text>().color = new Color(1f, 0.8f, 0f); // Gold

            // Achievements
            GameObject achievementsObj = CreateText("AchievementsText", panel.transform, "NO ACHIEVEMENTS", 12, TextAnchor.MiddleCenter);
            RectTransform achievementsRect = achievementsObj.GetComponent<RectTransform>();
            achievementsRect.anchoredPosition = new Vector2(0, 0);
            achievementsRect.sizeDelta = new Vector2(220, 150);

            // Tap to Return
            GameObject tapObj = CreateText("TapToReturnText", panel.transform, "TAP TO RETURN", 14, TextAnchor.MiddleCenter);
            RectTransform tapRect = tapObj.GetComponent<RectTransform>();
            tapRect.anchoredPosition = new Vector2(0, -120);
            tapRect.sizeDelta = new Vector2(200, 30);

            // Add script
            WinPanelUI script = panel.AddComponent<WinPanelUI>();
            SerializedObject so = new SerializedObject(script);
            so.FindProperty("titleText").objectReferenceValue = titleObj.GetComponent<Text>();
            so.FindProperty("achievementsText").objectReferenceValue = achievementsObj.GetComponent<Text>();
            so.FindProperty("tapToReturnText").objectReferenceValue = tapObj.GetComponent<Text>();
            so.ApplyModifiedProperties();

            return panel;
        }

        private static GameObject BuildAchievementToast(Transform parent)
        {
            GameObject panel = new GameObject("AchievementToast");
            panel.transform.SetParent(parent, false);
            panel.AddComponent<CanvasRenderer>();
            Image img = panel.AddComponent<Image>();
            img.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 1f);
            rect.anchorMax = new Vector2(0.5f, 1f);
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0, -30);
            rect.sizeDelta = new Vector2(220, 60);

            GameObject textObj = CreateText("ToastText", panel.transform, "ACHIEVEMENT!", 12, TextAnchor.MiddleCenter);
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            panel.SetActive(false);

            return panel;
        }

        // Helper Methods
        private static GameObject CreatePanel(string name, Transform parent)
        {
            GameObject panel = new GameObject(name);
            panel.transform.SetParent(parent, false);
            panel.AddComponent<CanvasRenderer>();
            panel.AddComponent<Image>();
            panel.AddComponent<CanvasGroup>();

            RectTransform rect = panel.GetComponent<RectTransform>();
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.sizeDelta = Vector2.zero;

            return panel;
        }

        private static void SetPanelColor(GameObject panel, Color color)
        {
            panel.GetComponent<Image>().color = color;
        }

        private static GameObject CreateText(string name, Transform parent, string content, int fontSize, TextAnchor anchor)
        {
            GameObject textObj = new GameObject(name);
            textObj.transform.SetParent(parent, false);
            textObj.AddComponent<CanvasRenderer>();
            Text text = textObj.AddComponent<Text>();
            text.text = content;
            text.fontSize = fontSize;
            text.alignment = anchor;
            text.color = Color.white;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

            RectTransform rect = textObj.GetComponent<RectTransform>();
            rect.anchoredPosition = Vector2.zero;

            return textObj;
        }

        private static GameObject CreateButton(string name, Transform parent, string label, Vector2 position)
        {
            GameObject btnObj = new GameObject(name);
            btnObj.transform.SetParent(parent, false);
            btnObj.AddComponent<CanvasRenderer>();
            Image img = btnObj.AddComponent<Image>();
            img.color = new Color(0.3f, 0.3f, 0.3f);
            btnObj.AddComponent<Button>();

            RectTransform rect = btnObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(80, 30);
            rect.anchoredPosition = position;

            GameObject textObj = CreateText("Text", btnObj.transform, label, 12, TextAnchor.MiddleCenter);
            RectTransform textRect = textObj.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.sizeDelta = Vector2.zero;

            return btnObj;
        }

        private static GameObject CreateSlider(string name, Transform parent, string label, Vector2 position)
        {
            GameObject sliderObj = new GameObject(name);
            sliderObj.transform.SetParent(parent, false);
            sliderObj.AddComponent<CanvasRenderer>();
            Slider slider = sliderObj.AddComponent<Slider>();

            RectTransform rect = sliderObj.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(180, 20);
            rect.anchoredPosition = position;

            // Background
            GameObject bg = new GameObject("Background");
            bg.transform.SetParent(sliderObj.transform, false);
            bg.AddComponent<CanvasRenderer>();
            Image bgImg = bg.AddComponent<Image>();
            bgImg.color = new Color(0.2f, 0.2f, 0.2f);
            RectTransform bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = new Vector2(0.25f, 0);
            bgRect.anchorMax = Vector2.one;
            bgRect.sizeDelta = Vector2.zero;

            // Fill Area
            GameObject fillArea = new GameObject("Fill Area");
            fillArea.transform.SetParent(sliderObj.transform, false);
            RectTransform fillAreaRect = fillArea.GetComponent<RectTransform>();
            fillAreaRect.anchorMin = new Vector2(0.25f, 0);
            fillAreaRect.anchorMax = Vector2.one;
            fillAreaRect.sizeDelta = Vector2.zero;

            GameObject fill = new GameObject("Fill");
            fill.transform.SetParent(fillArea.transform, false);
            fill.AddComponent<CanvasRenderer>();
            Image fillImg = fill.AddComponent<Image>();
            fillImg.color = new Color(0.5f, 0.8f, 0.3f);
            RectTransform fillRect = fill.GetComponent<RectTransform>();
            fillRect.anchorMin = Vector2.zero;
            fillRect.anchorMax = Vector2.one;
            fillRect.sizeDelta = Vector2.zero;

            // Label
            GameObject labelObj = CreateText("Label", sliderObj.transform, label, 12, TextAnchor.MiddleLeft);
            RectTransform labelRect = labelObj.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0, 0);
            labelRect.anchorMax = new Vector2(0.25f, 1);
            labelRect.sizeDelta = Vector2.zero;

            slider.fillRect = fillRect;
            slider.value = 0.5f;

            return sliderObj;
        }
    }
}
