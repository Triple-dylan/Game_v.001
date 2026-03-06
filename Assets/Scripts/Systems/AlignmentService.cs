using System;
using BlackLedger.Data;

namespace BlackLedger.Systems
{
    public sealed class AlignmentService
    {
        private readonly int min;
        private readonly int max;
        private readonly int radiantThreshold;
        private readonly int profaneThreshold;

        private int alignment;
        private AlignmentTier currentTier;

        public AlignmentService(int minAlignment, int maxAlignment, int radiantTierThreshold, int profaneTierThreshold)
        {
            min = minAlignment;
            max = maxAlignment;
            radiantThreshold = radiantTierThreshold;
            profaneThreshold = profaneTierThreshold;
            alignment = 0;
            currentTier = ResolveTier(alignment);
        }

        public event Action<int, AlignmentTier> AlignmentChanged;
        public event Action<AlignmentTier> TierChanged;

        public int Alignment => alignment;
        public AlignmentTier CurrentTier => currentTier;

        public void SetAlignment(int value)
        {
            int clamped = Clamp(value);
            if (clamped == alignment)
            {
                return;
            }

            alignment = clamped;
            NotifyChanges();
        }

        public void AddAlignment(int delta)
        {
            SetAlignment(alignment + delta);
        }

        public int Clamp(int value)
        {
            if (value < min)
            {
                return min;
            }

            if (value > max)
            {
                return max;
            }

            return value;
        }

        private void NotifyChanges()
        {
            AlignmentTier newTier = ResolveTier(alignment);
            AlignmentChanged?.Invoke(alignment, newTier);

            if (newTier == currentTier)
            {
                return;
            }

            currentTier = newTier;
            TierChanged?.Invoke(currentTier);
        }

        private AlignmentTier ResolveTier(int value)
        {
            if (value >= radiantThreshold)
            {
                return AlignmentTier.Radiant;
            }

            if (value <= profaneThreshold)
            {
                return AlignmentTier.Profane;
            }

            return AlignmentTier.Neutral;
        }
    }
}
