using UnityEngine;
using UnityEngine.UI;
using YeetItSpaceEdition.Data;
using YeetItSpaceEdition.Managers;

namespace YeetItSpaceEdition.UI
{
    public class CharacterSelectPanelUI : MonoBehaviour
    {
        [Header("Characters")]
        [SerializeField] private CharacterData[] characters;

        [Header("UI Elements")]
        [SerializeField] private Image[] characterPortraits;
        [SerializeField] private GameObject selectionCursor;
        [SerializeField] private Slider strengthBar;
        [SerializeField] private Slider staminaBar;
        [SerializeField] private Slider intelligenceBar;
        [SerializeField] private Text characterNameText;
        [SerializeField] private Button confirmButton;

        private int selectedIndex = 0;

        private void Start()
        {
            if (confirmButton != null)
            {
                confirmButton.onClick.AddListener(OnConfirm);
            }

            // Setup character portraits
            for (int i = 0; i < characterPortraits.Length && i < characters.Length; i++)
            {
                if (characterPortraits[i] != null && characters[i] != null)
                {
                    characterPortraits[i].sprite = characters[i].portrait;

                    // Add button component for selection
                    int index = i;
                    Button btn = characterPortraits[i].gameObject.GetComponent<Button>();
                    if (btn == null)
                    {
                        btn = characterPortraits[i].gameObject.AddComponent<Button>();
                    }
                    btn.onClick.AddListener(() => SelectCharacter(index));
                }
            }

            SelectCharacter(0);
        }

        private void SelectCharacter(int index)
        {
            if (index < 0 || index >= characters.Length) return;

            selectedIndex = index;

            // Update selection cursor position
            if (selectionCursor != null && characterPortraits.Length > index)
            {
                selectionCursor.transform.position = characterPortraits[index].transform.position;
            }

            // Update stat bars
            CharacterData character = characters[index];
            if (character != null)
            {
                if (strengthBar != null)
                {
                    strengthBar.value = (character.strength - 0.8f) / (1.4f - 0.8f);
                }
                if (staminaBar != null)
                {
                    staminaBar.value = (character.stamina - 0.7f) / (1.2f - 0.7f);
                }
                if (intelligenceBar != null)
                {
                    intelligenceBar.value = (character.intelligence - 0.6f) / (1.3f - 0.6f);
                }
                if (characterNameText != null)
                {
                    characterNameText.text = character.characterName;
                }
            }
        }

        private void OnConfirm()
        {
            if (GameManager.Instance != null && characters.Length > selectedIndex)
            {
                GameManager.Instance.SelectCharacter(characters[selectedIndex]);
                GameManager.Instance.StartGame();
            }
        }

        private void Update()
        {
            // Allow double-tap on portrait to confirm
            if (Input.GetMouseButtonDown(0) || (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began))
            {
                // This is handled by the button component on portraits
            }
        }
    }
}
