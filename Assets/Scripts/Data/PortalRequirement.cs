using UnityEngine;

namespace BlackLedger.Data
{
    [System.Serializable]
    public sealed class PortalRequirement
    {
        [SerializeField] private string targetSceneName = "Combat_Sandbox";
        [SerializeField] private string requiredFlag = string.Empty;
        [SerializeField] private bool requireTier;
        [SerializeField] private AlignmentTier requiredTier = AlignmentTier.Neutral;

        public string TargetSceneName => targetSceneName;
        public string RequiredFlag => requiredFlag;
        public bool RequireTier => requireTier;
        public AlignmentTier RequiredTier => requiredTier;

        public void Configure(string sceneName, string flag, bool needsTier, AlignmentTier tier)
        {
            targetSceneName = sceneName;
            requiredFlag = flag;
            requireTier = needsTier;
            requiredTier = tier;
        }
    }
}
