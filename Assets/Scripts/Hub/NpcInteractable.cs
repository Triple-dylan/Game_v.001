using BlackLedger.Data;
using BlackLedger.Systems;
using UnityEngine;

namespace BlackLedger.Hub
{
    public sealed class NpcInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string npcId = "npc.id";
        [SerializeField] private string promptText = "E Interact";
        [SerializeField] private DialogueNodeSO startingDialogue;
        [SerializeField] private DialogueRunner dialogueRunner;

        public bool CanInteract(PlayerContext ctx)
        {
            return ctx != null && startingDialogue != null;
        }

        public string GetPromptText()
        {
            return promptText;
        }

        public void Interact(PlayerContext ctx)
        {
            if (dialogueRunner == null)
            {
                dialogueRunner = FindFirstObjectByType<DialogueRunner>();
            }

            dialogueRunner?.StartDialogue(startingDialogue);
        }

        public string NpcId => npcId;

        public void Configure(string id, DialogueNodeSO dialogue, DialogueRunner runner)
        {
            npcId = id;
            startingDialogue = dialogue;
            dialogueRunner = runner;
        }
    }
}
