using System.Collections.Generic;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Combat
{
    public sealed class DeckRuntimeState
    {
        private readonly List<CardDefinitionSO> drawPile = new();
        private readonly List<CardDefinitionSO> hand = new();
        private readonly List<CardDefinitionSO> discardPile = new();
        private readonly List<CardDefinitionSO> exhaustPile = new();

        public IReadOnlyList<CardDefinitionSO> DrawPile => drawPile;
        public IReadOnlyList<CardDefinitionSO> Hand => hand;
        public IReadOnlyList<CardDefinitionSO> DiscardPile => discardPile;
        public IReadOnlyList<CardDefinitionSO> ExhaustPile => exhaustPile;

        public int DrawPileCount => drawPile.Count;
        public int HandCount => hand.Count;

        public void Initialize(IEnumerable<CardDefinitionSO> cards, bool shuffle)
        {
            drawPile.Clear();
            hand.Clear();
            discardPile.Clear();
            exhaustPile.Clear();

            if (cards != null)
            {
                foreach (CardDefinitionSO card in cards)
                {
                    if (card != null)
                    {
                        drawPile.Add(card);
                    }
                }
            }

            if (shuffle)
            {
                Shuffle(drawPile);
            }
        }

        public int DrawWithAceBonus(int initialDrawCount, int aceBonusDrawCount)
        {
            int totalDrawn = 0;
            int toDraw = Mathf.Max(0, initialDrawCount);

            while (toDraw > 0)
            {
                if (!TryDrawOne(out CardDefinitionSO drawn))
                {
                    break;
                }

                totalDrawn += 1;
                toDraw -= 1;

                if (drawn != null && drawn.IsPlayingCard && drawn.Rank == PlayingCardRank.Ace)
                {
                    toDraw += Mathf.Max(0, aceBonusDrawCount);
                }
            }

            return totalDrawn;
        }

        public bool TryDrawOne(out CardDefinitionSO drawn)
        {
            drawn = null;
            if (drawPile.Count == 0)
            {
                return false;
            }

            int lastIndex = drawPile.Count - 1;
            drawn = drawPile[lastIndex];
            drawPile.RemoveAt(lastIndex);
            hand.Add(drawn);
            return true;
        }

        public int MulliganSelected(IReadOnlyList<int> selectedHandIndices, int maxSwapCount)
        {
            if (selectedHandIndices == null || selectedHandIndices.Count == 0)
            {
                return 0;
            }

            int allowed = Mathf.Clamp(maxSwapCount, 0, selectedHandIndices.Count);
            List<int> ordered = new(selectedHandIndices);
            ordered.Sort();
            ordered.Reverse();

            int swapped = 0;
            for (int i = 0; i < ordered.Count && swapped < allowed; i++)
            {
                int idx = ordered[i];
                if (idx < 0 || idx >= hand.Count)
                {
                    continue;
                }

                discardPile.Add(hand[idx]);
                hand.RemoveAt(idx);
                swapped += 1;
            }

            for (int i = 0; i < swapped; i++)
            {
                if (!TryDrawOne(out _))
                {
                    break;
                }
            }

            return swapped;
        }

        public void MoveSelectedToDiscard(IReadOnlyList<int> selectedHandIndices)
        {
            if (selectedHandIndices == null || selectedHandIndices.Count == 0)
            {
                return;
            }

            List<int> ordered = new(selectedHandIndices);
            ordered.Sort();
            ordered.Reverse();

            for (int i = 0; i < ordered.Count; i++)
            {
                int idx = ordered[i];
                if (idx < 0 || idx >= hand.Count)
                {
                    continue;
                }

                discardPile.Add(hand[idx]);
                hand.RemoveAt(idx);
            }
        }

        public bool RemoveFromHandAt(int handIndex, out CardDefinitionSO removed)
        {
            removed = null;
            if (handIndex < 0 || handIndex >= hand.Count)
            {
                return false;
            }

            removed = hand[handIndex];
            hand.RemoveAt(handIndex);
            return true;
        }

        public bool RemoveCardFromHand(CardDefinitionSO card)
        {
            if (card == null)
            {
                return false;
            }

            return hand.Remove(card);
        }

        public void MoveCardToDiscard(CardDefinitionSO card)
        {
            if (card == null)
            {
                return;
            }

            discardPile.Add(card);
        }

        public void MoveCardToExhaust(CardDefinitionSO card)
        {
            if (card == null)
            {
                return;
            }

            exhaustPile.Add(card);
        }

        public void AddCardToDiscard(CardDefinitionSO card)
        {
            if (card == null)
            {
                return;
            }

            discardPile.Add(card);
        }

        public bool HasAtLeastNormalCardsInHand(int count)
        {
            int normals = 0;
            for (int i = 0; i < hand.Count; i++)
            {
                if (hand[i] != null && hand[i].IsPlayingCard)
                {
                    normals += 1;
                }
            }

            return normals >= count;
        }

        public int CountNormalCardsInHand()
        {
            int normals = 0;
            for (int i = 0; i < hand.Count; i++)
            {
                if (hand[i] != null && hand[i].IsPlayingCard)
                {
                    normals += 1;
                }
            }

            return normals;
        }

        public static void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int swap = Random.Range(0, i + 1);
                (list[i], list[swap]) = (list[swap], list[i]);
            }
        }
    }
}
