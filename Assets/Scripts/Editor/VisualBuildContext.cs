#if UNITY_EDITOR
using System;

namespace BlackLedger.Editor
{
    public static class VisualBuildContext
    {
        public static bool FastModeEnabled { get; private set; }
        public static bool HubOnlyBuild { get; private set; }

        public static IDisposable Push(bool fastModeEnabled, bool hubOnlyBuild)
        {
            return new Scope(fastModeEnabled, hubOnlyBuild);
        }

        private sealed class Scope : IDisposable
        {
            private readonly bool previousFastMode;
            private readonly bool previousHubOnly;
            private bool disposed;

            public Scope(bool fastModeEnabled, bool hubOnlyBuild)
            {
                previousFastMode = FastModeEnabled;
                previousHubOnly = HubOnlyBuild;

                FastModeEnabled = fastModeEnabled;
                HubOnlyBuild = hubOnlyBuild;
            }

            public void Dispose()
            {
                if (disposed)
                {
                    return;
                }

                FastModeEnabled = previousFastMode;
                HubOnlyBuild = previousHubOnly;
                disposed = true;
            }
        }
    }
}
#endif
