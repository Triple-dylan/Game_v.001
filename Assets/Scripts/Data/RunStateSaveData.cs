using System;
using System.Collections.Generic;

namespace BlackLedger.Data
{
    [Serializable]
    public sealed class RunStateSaveData
    {
        public string runId;
        public int runSeed;
        public string selectedTotemId;
        public int fatigueCounter;
        public int currentEncounterIndex;
        public bool runActive;

        public List<string> playerDrawPile = new();
        public List<string> playerHand = new();
        public List<string> playerDiscardPile = new();
    }
}
