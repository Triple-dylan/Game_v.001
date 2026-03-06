using System;
using System.Collections.Generic;
using UnityEngine;

namespace BlackLedger.Data
{
    [Serializable]
    public sealed class DialogueChoiceData
    {
        [SerializeField] private string choiceText = "Continue";
        [SerializeField] private int alignmentDelta;
        [SerializeField] private string requiredFlag = string.Empty;
        [SerializeField] private string grantedFlag = string.Empty;
        [SerializeField] private DialogueNodeSO nextNode;
        [SerializeField] private bool endsDialogue;

        public string ChoiceText => choiceText;
        public int AlignmentDelta => alignmentDelta;
        public string RequiredFlag => requiredFlag;
        public string GrantedFlag => grantedFlag;
        public DialogueNodeSO NextNode => nextNode;
        public bool EndsDialogue => endsDialogue;
    }

    [CreateAssetMenu(menuName = "Black Ledger/Dialogue/Dialogue Node", fileName = "DialogueNode_")]
    public sealed class DialogueNodeSO : ScriptableObject
    {
        [SerializeField] private string speakerName = "Speaker";
        [TextArea(2, 8)]
        [SerializeField] private string text = "Dialogue text";
        [SerializeField] private List<DialogueChoiceData> choices = new();

        public string SpeakerName => speakerName;
        public string Text => text;
        public IReadOnlyList<DialogueChoiceData> Choices => choices;
    }
}
