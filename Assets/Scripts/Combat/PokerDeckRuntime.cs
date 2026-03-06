using System.Collections.Generic;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class PokerDeckRuntime
    {
        private readonly List<CardDefinitionSO> baseDeck = new();
        private readonly List<CardDefinitionSO> drawPile = new();

        public void InitializeStandardDeck()
        {
            baseDeck.Clear();
            drawPile.Clear();

            for (int suitIndex = 0; suitIndex < 4; suitIndex++)
            {
                for (int rankValue = 2; rankValue <= 14; rankValue++)
                {
                    CardDefinitionSO card = ScriptableObject.CreateInstance<CardDefinitionSO>();
                    card.ConfigureAsPlayingCard((PlayingCardSuit)suitIndex, (PlayingCardRank)rankValue);
                    baseDeck.Add(card);
                }
            }

            RebuildDrawPile();
            Shuffle(drawPile);
        }

        public List<CardDefinitionSO> Draw(int count)
        {
            if (baseDeck.Count == 0)
            {
                InitializeStandardDeck();
            }

            List<CardDefinitionSO> hand = new();
            for (int i = 0; i < count; i++)
            {
                if (drawPile.Count == 0)
                {
                    RebuildDrawPile();
                    Shuffle(drawPile);
                }

                CardDefinitionSO next = drawPile[drawPile.Count - 1];
                drawPile.RemoveAt(drawPile.Count - 1);
                hand.Add(next);
            }

            return hand;
        }

        private void RebuildDrawPile()
        {
            drawPile.Clear();
            drawPile.AddRange(baseDeck);
        }

        private static void Shuffle(List<CardDefinitionSO> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int swapIndex = Random.Range(0, i + 1);
                (list[i], list[swapIndex]) = (list[swapIndex], list[i]);
            }
        }
    }
}
