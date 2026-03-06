using System.Collections.Generic;
using BlackLedger.Data;
using BlackLedger.Systems;
using BlackLedger.UI;
using UnityEngine;

namespace BlackLedger.Hub
{
    public sealed class DialogueRunner : MonoBehaviour
    {
        [SerializeField] private DialogueUIController dialogueUI;

        private DialogueNodeSO currentNode;
        private readonly List<DialogueChoiceData> validChoices = new();

        private void Awake()
        {
            if (dialogueUI == null)
            {
                dialogueUI = FindFirstObjectByType<DialogueUIController>();
            }

            dialogueUI?.Hide();
        }

        public void Configure(DialogueUIController uiController)
        {
            dialogueUI = uiController;
        }

        public void StartDialogue(DialogueNodeSO startingNode)
        {
            if (startingNode == null || GameBootstrap.Services == null)
            {
                return;
            }

            currentNode = startingNode;
            RenderCurrentNode();
        }

        private void RenderCurrentNode()
        {
            if (currentNode == null)
            {
                dialogueUI?.Hide();
                return;
            }

            validChoices.Clear();
            IReadOnlyList<DialogueChoiceData> allChoices = currentNode.Choices;
            for (int i = 0; i < allChoices.Count; i++)
            {
                DialogueChoiceData choice = allChoices[i];
                if (choice == null)
                {
                    continue;
                }

                if (GameBootstrap.Services.Flags.HasFlag(choice.RequiredFlag))
                {
                    validChoices.Add(choice);
                }
            }

            dialogueUI?.Show(currentNode, validChoices, HandleChoiceSelected);
        }

        private void HandleChoiceSelected(int visibleChoiceIndex)
        {
            if (visibleChoiceIndex < 0 || visibleChoiceIndex >= validChoices.Count)
            {
                return;
            }

            DialogueChoiceData selected = validChoices[visibleChoiceIndex];

            if (!string.IsNullOrWhiteSpace(selected.GrantedFlag))
            {
                GameBootstrap.Services.Flags.GrantFlag(selected.GrantedFlag);
            }

            if (selected.AlignmentDelta != 0)
            {
                GameBootstrap.Services.Alignment.AddAlignment(selected.AlignmentDelta);
            }

            if (selected.EndsDialogue || selected.NextNode == null)
            {
                currentNode = null;
                dialogueUI?.Hide();
                return;
            }

            currentNode = selected.NextNode;
            RenderCurrentNode();
        }
    }
}
