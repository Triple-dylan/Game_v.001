using System.Collections.Generic;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class TotemRuntimeService
    {
        public int GetAceBonusDraw(int baseAceBonusDraw, TotemDefinitionSO selectedTotem)
        {
            int total = Mathf.Max(0, baseAceBonusDraw);
            if (selectedTotem != null && selectedTotem.EffectType == TotemEffectType.ExtraAceBonusDraw)
            {
                total += Mathf.Max(1, selectedTotem.FlatValue);
            }

            return total;
        }

        public bool TryApplyPairTrigger(
            TotemDefinitionSO selectedTotem,
            bool pairTriggered,
            bool alreadyTriggeredThisTurn,
            DeckRuntimeState playerDeck,
            CombatDeckFactory deckFactory,
            IReadOnlyList<CardDefinitionSO> playerSkillPool)
        {
            if (alreadyTriggeredThisTurn || selectedTotem == null || !pairTriggered || playerDeck == null || deckFactory == null)
            {
                return false;
            }

            if (selectedTotem.EffectType != TotemEffectType.PairCreatesRandomSkillToDiscard)
            {
                return false;
            }

            int createCount = Mathf.Max(1, selectedTotem.FlatValue);
            for (int i = 0; i < createCount; i++)
            {
                playerDeck.AddCardToDiscard(deckFactory.ChooseRandomSkill(playerSkillPool));
            }

            return true;
        }

        public int ApplyPlayerEndTurnEffect(
            TotemDefinitionSO selectedTotem,
            DeckRuntimeState playerDeck,
            CombatDeckFactory deckFactory)
        {
            if (selectedTotem == null || playerDeck == null || deckFactory == null)
            {
                return 0;
            }

            if (selectedTotem.EffectType != TotemEffectType.AddRandomNormalToDiscardEndPlayerTurn)
            {
                return 0;
            }

            int createCount = Mathf.Max(1, selectedTotem.FlatValue);
            for (int i = 0; i < createCount; i++)
            {
                playerDeck.AddCardToDiscard(deckFactory.CreateRandomPlayingCard());
            }

            return createCount;
        }
    }
}
