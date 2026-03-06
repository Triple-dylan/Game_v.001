using System;
using System.Collections.Generic;
using BlackLedger.Data;
using UnityEngine;
using UnityEngine.UI;

namespace BlackLedger.UI
{
    public sealed class DialogueUIController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup root;
        [SerializeField] private Text speakerText;
        [SerializeField] private Text bodyText;
        [SerializeField] private Transform choicesContainer;
        [SerializeField] private Button choiceButtonPrefab;

        private readonly List<Button> spawnedButtons = new();

        private void Awake()
        {
            Hide();
        }

        public void Show(DialogueNodeSO node, IReadOnlyList<DialogueChoiceData> validChoices, Action<int> onChoice)
        {
            if (node == null)
            {
                Hide();
                return;
            }

            if (speakerText != null)
            {
                speakerText.text = node.SpeakerName;
            }

            if (bodyText != null)
            {
                bodyText.text = node.Text;
            }

            RebuildChoices(validChoices, onChoice);
            SetVisible(true);
        }

        public void Hide()
        {
            ClearChoices();
            SetVisible(false);
        }

        private void RebuildChoices(IReadOnlyList<DialogueChoiceData> validChoices, Action<int> onChoice)
        {
            ClearChoices();

            if (choicesContainer == null || choiceButtonPrefab == null || validChoices == null)
            {
                return;
            }

            for (int i = 0; i < validChoices.Count; i++)
            {
                int index = i;
                DialogueChoiceData choice = validChoices[index];
                Button button = Instantiate(choiceButtonPrefab, choicesContainer);
                button.gameObject.SetActive(true);
                Text label = button.GetComponentInChildren<Text>();
                if (label != null)
                {
                    label.text = choice.ChoiceText;
                }

                button.onClick.AddListener(() => onChoice?.Invoke(index));
                spawnedButtons.Add(button);
            }
        }

        private void ClearChoices()
        {
            for (int i = 0; i < spawnedButtons.Count; i++)
            {
                if (spawnedButtons[i] != null)
                {
                    Destroy(spawnedButtons[i].gameObject);
                }
            }

            spawnedButtons.Clear();
        }

        private void SetVisible(bool visible)
        {
            if (root != null)
            {
                root.alpha = visible ? 1f : 0f;
                root.interactable = visible;
                root.blocksRaycasts = visible;
                return;
            }

            gameObject.SetActive(visible);
        }
    }
}
