using UnityEngine;
using UnityEngine.UI;
using UnityEditor;
using System.Linq;
using YeetItSpaceEdition.Gameplay;
using YeetItSpaceEdition.Managers;
using YeetItSpaceEdition.Data;

namespace YeetItSpaceEdition.Editor
{
    public class GameObjectBuilder : EditorWindow
    {
        [MenuItem("YeetIt/Setup Rocket GameObject")]
        public static void SetupRocket()
        {
            // Check if Rocket already exists
            GameObject existing = GameObject.Find("Rocket");
            if (existing != null)
            {
                if (!EditorUtility.DisplayDialog("Rocket Exists",
                    "A Rocket GameObject already exists. Replace it?",
                    "Yes", "Cancel"))
                {
                    return;
                }
                DestroyImmediate(existing);
            }

            // Create Rocket
            GameObject rocket = new GameObject("Rocket");
            rocket.transform.position = new Vector3(-3, -3, 0);

            // Add Sprite Renderer
            SpriteRenderer sr = rocket.AddComponent<SpriteRenderer>();
            sr.color = Color.white;
            sr.sortingLayerName = "Projectile";

            // Create simple square sprite programmatically
            Texture2D tex = new Texture2D(16, 16);
            Color[] pixels = new Color[16 * 16];
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.white;
            tex.SetPixels(pixels);
            tex.Apply();
            tex.filterMode = FilterMode.Point;

            Sprite sprite = Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0.5f), 16);
            sr.sprite = sprite;

            // Add Rigidbody2D
            Rigidbody2D rb = rocket.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0;
            rb.isKinematic = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            // Add Circle Collider
            CircleCollider2D col = rocket.AddComponent<CircleCollider2D>();
            col.radius = 0.5f;

            // Add Line Renderer for trajectory
            LineRenderer lr = rocket.AddComponent<LineRenderer>();
            lr.startWidth = 0.1f;
            lr.endWidth = 0.1f;
            lr.material = new Material(Shader.Find("Sprites/Default"));
            lr.startColor = Color.yellow;
            lr.endColor = Color.yellow;
            lr.enabled = false;
            lr.positionCount = 2;

            // Add ProjectileController
            ProjectileController projController = rocket.AddComponent<ProjectileController>();

            // Add InputController
            InputController inputController = rocket.AddComponent<InputController>();

            // Wire up references using SerializedObject
            SerializedObject so = new SerializedObject(inputController);
            so.FindProperty("rocketTransform").objectReferenceValue = rocket.transform;
            so.FindProperty("trajectoryLine").objectReferenceValue = lr;
            so.ApplyModifiedProperties();

            Debug.Log("Rocket GameObject created and configured!");
            Selection.activeGameObject = rocket;
        }

        [MenuItem("YeetIt/Setup AudioManager")]
        public static void SetupAudioManager()
        {
            GameObject existing = GameObject.Find("AudioManager");
            if (existing != null)
            {
                if (!EditorUtility.DisplayDialog("AudioManager Exists",
                    "An AudioManager already exists. Replace it?",
                    "Yes", "Cancel"))
                {
                    return;
                }
                DestroyImmediate(existing);
            }

            GameObject audioMgr = new GameObject("AudioManager");

            // Add two AudioSource components
            AudioSource musicSource = audioMgr.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = 0.5f;

            AudioSource sfxSource = audioMgr.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
            sfxSource.volume = 0.7f;

            // Add AudioManager script
            AudioManager manager = audioMgr.AddComponent<AudioManager>();

            // Wire references
            SerializedObject so = new SerializedObject(manager);
            so.FindProperty("musicSource").objectReferenceValue = musicSource;
            so.FindProperty("sfxSource").objectReferenceValue = sfxSource;
            so.ApplyModifiedProperties();

            Debug.Log("AudioManager created and configured!");
            Selection.activeGameObject = audioMgr;
        }

        [MenuItem("YeetIt/Setup AchievementSystem")]
        public static void SetupAchievementSystem()
        {
            // First ensure there's a Canvas
            Canvas canvas = FindObjectOfType<Canvas>();
            if (canvas == null)
            {
                Debug.LogError("No Canvas found! Please create a Canvas first or run 'Build Complete UI'.");
                return;
            }

            // Find or create toast panel
            Transform toastTransform = canvas.transform.Find("AchievementToast");
            GameObject toast;

            if (toastTransform == null)
            {
                // Create toast panel
                toast = new GameObject("AchievementToast");
                toast.transform.SetParent(canvas.transform, false);
                toast.AddComponent<CanvasRenderer>();
                Image img = toast.AddComponent<Image>();
                img.color = new Color(0.2f, 0.2f, 0.2f, 0.9f);

                RectTransform rect = toast.GetComponent<RectTransform>();
                rect.anchorMin = new Vector2(0.5f, 1f);
                rect.anchorMax = new Vector2(0.5f, 1f);
                rect.pivot = new Vector2(0.5f, 1f);
                rect.anchoredPosition = new Vector2(0, -30);
                rect.sizeDelta = new Vector2(220, 60);

                // Add text
                GameObject textObj = new GameObject("ToastText");
                textObj.transform.SetParent(toast.transform, false);
                textObj.AddComponent<CanvasRenderer>();
                Text text = textObj.AddComponent<Text>();
                text.text = "ACHIEVEMENT!";
                text.fontSize = 12;
                text.alignment = TextAnchor.MiddleCenter;
                text.color = Color.white;
                text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");

                RectTransform textRect = textObj.GetComponent<RectTransform>();
                textRect.anchorMin = Vector2.zero;
                textRect.anchorMax = Vector2.one;
                textRect.sizeDelta = Vector2.zero;

                toast.SetActive(false);
            }
            else
            {
                toast = toastTransform.gameObject;
            }

            // Create or find AchievementSystem GameObject
            GameObject existing = GameObject.Find("AchievementSystem");
            if (existing != null)
            {
                DestroyImmediate(existing);
            }

            GameObject achSystem = new GameObject("AchievementSystem");
            AchievementSystem manager = achSystem.AddComponent<AchievementSystem>();

            // Wire references
            SerializedObject so = new SerializedObject(manager);
            so.FindProperty("toastPanel").objectReferenceValue = toast;

            Transform textTransform = toast.transform.Find("ToastText");
            if (textTransform != null)
            {
                so.FindProperty("toastText").objectReferenceValue = textTransform.GetComponent<Text>();
            }

            so.ApplyModifiedProperties();

            Debug.Log("AchievementSystem created and configured!");
            Selection.activeGameObject = achSystem;
        }

        [MenuItem("YeetIt/Setup Everything (Complete Scene)")]
        public static void SetupEverything()
        {
            if (!EditorUtility.DisplayDialog("Complete Setup",
                "This will set up the entire scene with all GameObjects and UI. Continue?",
                "Yes", "Cancel"))
            {
                return;
            }

            // Build UI first
            UIBuilder.BuildCompleteUI();

            // Then create GameObjects
            SetupRocket();
            SetupAudioManager();
            SetupAchievementSystem();

            // Wire up GameManager planets
            WireUpGameManagerPlanets();

            Debug.Log("=== COMPLETE SETUP FINISHED! ===");
            EditorUtility.DisplayDialog("Success",
                "Scene setup complete! You can now:\n" +
                "1. Assign character portraits\n" +
                "2. Add audio clips\n" +
                "3. Press Play to test!",
                "OK");
        }

        private static void WireUpGameManagerPlanets()
        {
            GameManager gm = FindObjectOfType<GameManager>();
            if (gm == null)
            {
                Debug.LogWarning("GameManager not found, skipping planet assignment.");
                return;
            }

            // Load planet assets
            string[] planetGuids = AssetDatabase.FindAssets("t:PlanetData", new[] { "Assets/Data/Planets" });
            if (planetGuids.Length == 0)
            {
                Debug.LogWarning("No PlanetData assets found.");
                return;
            }

            SerializedObject so = new SerializedObject(gm);
            SerializedProperty planetsProp = so.FindProperty("planets");

            planetsProp.arraySize = planetGuids.Length;

            int index = 0;
            // Try to load in order: Earth, Moon, Mars, Jupiter
            string[] planetNames = { "Earth", "Moon", "Mars", "Jupiter" };
            foreach (string planetName in planetNames)
            {
                foreach (string guid in planetGuids)
                {
                    string path = AssetDatabase.GUIDToAssetPath(guid);
                    if (path.Contains(planetName))
                    {
                        var planet = AssetDatabase.LoadAssetAtPath<ScriptableObject>(path);
                        if (planet != null && index < planetsProp.arraySize)
                        {
                            planetsProp.GetArrayElementAtIndex(index).objectReferenceValue = planet;
                            index++;
                        }
                        break;
                    }
                }
            }

            so.ApplyModifiedProperties();
            Debug.Log($"Assigned {index} planets to GameManager.");
        }

        [MenuItem("YeetIt/Wire Up Character Portraits")]
        public static void WireUpCharacterPortraits()
        {
            // Find SelectPanel
            CharacterSelectPanelUI selectUI = FindObjectOfType<CharacterSelectPanelUI>();
            if (selectUI == null)
            {
                Debug.LogError("CharacterSelectPanelUI not found! Please build UI first.");
                return;
            }

            // Find character images
            string[] imageGuids = AssetDatabase.FindAssets("t:Texture2D InShot", new[] { "Assets/Sprites/Characters" });
            if (imageGuids.Length < 3)
            {
                Debug.LogWarning($"Only found {imageGuids.Length} character images. Need 3.");
                return;
            }

            // Load character data assets
            string[] characterGuids = AssetDatabase.FindAssets("t:CharacterData", new[] { "Assets/Data/Characters" });
            if (characterGuids.Length < 3)
            {
                Debug.LogWarning($"Only found {characterGuids.Length} character data assets. Need 3.");
                return;
            }

            // Create sprites from images and assign to character data
            string[] characterNames = { "Brute", "Balanced", "Pilot" };

            for (int i = 0; i < 3 && i < imageGuids.Length && i < characterGuids.Length; i++)
            {
                // Load image
                string imagePath = AssetDatabase.GUIDToAssetPath(imageGuids[i]);
                Texture2D texture = AssetDatabase.LoadAssetAtPath<Texture2D>(imagePath);

                if (texture != null)
                {
                    // Configure as sprite
                    TextureImporter importer = AssetImporter.GetAtPath(imagePath) as TextureImporter;
                    if (importer != null)
                    {
                        importer.textureType = TextureImporterType.Sprite;
                        importer.spritePixelsPerUnit = 100;
                        importer.filterMode = FilterMode.Point;
                        importer.textureCompression = TextureImporterCompression.Uncompressed;
                        AssetDatabase.ImportAsset(imagePath, ImportAssetOptions.ForceUpdate);
                    }

                    // Reload as sprite
                    Sprite sprite = AssetDatabase.LoadAssetAtPath<Sprite>(imagePath);

                    // Find matching character data
                    foreach (string charGuid in characterGuids)
                    {
                        string charPath = AssetDatabase.GUIDToAssetPath(charGuid);
                        if (charPath.Contains(characterNames[i]))
                        {
                            ScriptableObject charData = AssetDatabase.LoadAssetAtPath<ScriptableObject>(charPath);
                            if (charData != null && sprite != null)
                            {
                                SerializedObject so = new SerializedObject(charData);
                                so.FindProperty("portrait").objectReferenceValue = sprite;
                                so.ApplyModifiedProperties();
                                Debug.Log($"Assigned portrait to {characterNames[i]}");
                            }
                            break;
                        }
                    }
                }
            }

            Debug.Log("Character portraits configured!");
        }
    }
}
