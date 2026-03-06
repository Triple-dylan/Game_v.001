using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class FatigueRuntimeService
    {
        public bool ShouldApplyFatigue(bool fatigueEnabled, DeckRuntimeState deckState)
        {
            if (!fatigueEnabled || deckState == null)
            {
                return false;
            }

            return deckState.DrawPileCount <= 0;
        }

        public int ApplyFatigue(ref int fatigueCounter, ref int health)
        {
            fatigueCounter += 1;
            health = Mathf.Max(0, health - fatigueCounter);
            return fatigueCounter;
        }
    }
}
