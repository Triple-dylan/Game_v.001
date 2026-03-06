using System;
using System.Collections.Generic;
using BlackLedger.Combat;
using BlackLedger.Data;
using UnityEngine;

namespace BlackLedger.Systems
{
    public sealed class RunStateService
    {
        private RunStateSaveData state = new();

        public event Action StateChanged;

        public string SelectedTotemId => state.selectedTotemId;
        public int FatigueCounter => state.fatigueCounter;
        public string RunId => state.runId;
        public bool IsRunActive => state.runActive;

        public void StartNewRun(string selectedTotemId)
        {
            state = new RunStateSaveData
            {
                runId = Guid.NewGuid().ToString("N"),
                runSeed = UnityEngine.Random.Range(1, int.MaxValue),
                selectedTotemId = selectedTotemId,
                fatigueCounter = 0,
                currentEncounterIndex = 1,
                runActive = true,
            };
            StateChanged?.Invoke();
        }

        public void SetSelectedTotem(string totemId)
        {
            state.selectedTotemId = totemId ?? string.Empty;
            StateChanged?.Invoke();
        }

        public void SetFatigueCounter(int value)
        {
            state.fatigueCounter = Mathf.Max(0, value);
            StateChanged?.Invoke();
        }

        public int IncrementFatigue()
        {
            state.fatigueCounter += 1;
            StateChanged?.Invoke();
            return state.fatigueCounter;
        }

        public void ResetFatigue()
        {
            state.fatigueCounter = 0;
            StateChanged?.Invoke();
        }

        public void MarkRunEnded()
        {
            state.runActive = false;
            StateChanged?.Invoke();
        }

        public void CapturePlayerDeckState(DeckRuntimeState deck)
        {
            if (deck == null)
            {
                return;
            }

            state.playerDrawPile = ExportIds(deck.DrawPile);
            state.playerHand = ExportIds(deck.Hand);
            state.playerDiscardPile = ExportIds(deck.DiscardPile);
            StateChanged?.Invoke();
        }

        public RunStateSaveData Export()
        {
            return new RunStateSaveData
            {
                runId = state.runId,
                runSeed = state.runSeed,
                selectedTotemId = state.selectedTotemId,
                fatigueCounter = state.fatigueCounter,
                currentEncounterIndex = state.currentEncounterIndex,
                runActive = state.runActive,
                playerDrawPile = new List<string>(state.playerDrawPile ?? new List<string>()),
                playerHand = new List<string>(state.playerHand ?? new List<string>()),
                playerDiscardPile = new List<string>(state.playerDiscardPile ?? new List<string>()),
            };
        }

        public void Import(RunStateSaveData imported)
        {
            state = imported ?? new RunStateSaveData();
            state.playerDrawPile ??= new List<string>();
            state.playerHand ??= new List<string>();
            state.playerDiscardPile ??= new List<string>();
            StateChanged?.Invoke();
        }

        private static List<string> ExportIds(IReadOnlyList<CardDefinitionSO> cards)
        {
            List<string> ids = new();
            if (cards == null)
            {
                return ids;
            }

            for (int i = 0; i < cards.Count; i++)
            {
                CardDefinitionSO card = cards[i];
                if (card == null)
                {
                    continue;
                }

                ids.Add(card.CardId);
            }

            return ids;
        }
    }
}
