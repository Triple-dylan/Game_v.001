using BlackLedger.Data;
using BlackLedger.Systems;
using UnityEngine;

namespace BlackLedger.Hub
{
    public sealed class PortalInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private string promptText = "E Enter Portal";
        [SerializeField] private PortalRequirement requirement = new();

        public bool CanInteract(PlayerContext ctx)
        {
            if (ctx?.Services == null)
            {
                return false;
            }

            if (!ctx.Services.Flags.HasFlag(requirement.RequiredFlag))
            {
                return false;
            }

            if (requirement.RequireTier && ctx.Services.Alignment.CurrentTier != requirement.RequiredTier)
            {
                return false;
            }

            return true;
        }

        public string GetPromptText()
        {
            return promptText;
        }

        public void Interact(PlayerContext ctx)
        {
            if (ctx?.Services == null)
            {
                return;
            }

            ctx.Services.SceneFlow.LoadCombat(requirement.TargetSceneName);
            GameBootstrap.Instance?.RequestAutosave();
        }

        public void Configure(string sceneName, string requiredFlag, bool requiresTier, AlignmentTier tier)
        {
            requirement.Configure(sceneName, requiredFlag, requiresTier, tier);
        }
    }
}
