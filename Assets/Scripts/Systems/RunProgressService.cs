namespace BlackLedger.Systems
{
    public sealed class RunProgressService
    {
        private int totalEncounters;
        private int currentEncounterIndex;
        private bool runActive;

        public RunProgressService(int initialTotalEncounters)
        {
            totalEncounters = initialTotalEncounters <= 0 ? 1 : initialTotalEncounters;
        }

        public bool IsRunActive => runActive;
        public int CurrentEncounterIndex => currentEncounterIndex;
        public int TotalEncounters => totalEncounters;

        public void SetTotalEncounters(int total)
        {
            totalEncounters = total <= 0 ? 1 : total;
        }

        public void StartNewRun()
        {
            runActive = true;
            currentEncounterIndex = 1;
        }

        public void EnsureRunStarted()
        {
            if (!runActive)
            {
                StartNewRun();
            }
        }

        public bool AdvanceToNextEncounterOrComplete()
        {
            EnsureRunStarted();
            if (currentEncounterIndex < totalEncounters)
            {
                currentEncounterIndex++;
                return true;
            }

            ResetRun();
            return false;
        }

        public void ResetRun()
        {
            runActive = false;
            currentEncounterIndex = 0;
        }
    }
}
