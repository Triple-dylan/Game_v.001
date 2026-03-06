using BlackLedger.Data;
using BlackLedger.Systems;
using UnityEngine;
using UnityEngine.Rendering;

namespace BlackLedger.Hub
{
    public sealed class HubVariantController : MonoBehaviour
    {
        [Header("Environment Variants")]
        [SerializeField] private GameObject variantNeutral;
        [SerializeField] private GameObject variantRadiant;
        [SerializeField] private GameObject variantProfane;

        [Header("Post Processing Volumes")]
        [SerializeField] private Volume ppNeutral;
        [SerializeField] private Volume ppRadiant;
        [SerializeField] private Volume ppProfane;

        private void OnEnable()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            GameBootstrap.Services.Alignment.TierChanged += Refresh;
            Refresh(GameBootstrap.Services.Alignment.CurrentTier);
        }

        private void OnDisable()
        {
            if (GameBootstrap.Services == null)
            {
                return;
            }

            GameBootstrap.Services.Alignment.TierChanged -= Refresh;
        }

        public void Refresh(AlignmentTier tier)
        {
            SetVariant(variantNeutral, tier == AlignmentTier.Neutral);
            SetVariant(variantRadiant, tier == AlignmentTier.Radiant);
            SetVariant(variantProfane, tier == AlignmentTier.Profane);

            SetVolume(ppNeutral, tier == AlignmentTier.Neutral);
            SetVolume(ppRadiant, tier == AlignmentTier.Radiant);
            SetVolume(ppProfane, tier == AlignmentTier.Profane);
        }

        private static void SetVariant(GameObject target, bool enabled)
        {
            if (target != null)
            {
                target.SetActive(enabled);
            }
        }

        private static void SetVolume(Volume volume, bool enabled)
        {
            if (volume != null)
            {
                volume.weight = enabled ? 1f : 0f;
            }
        }
    }
}
