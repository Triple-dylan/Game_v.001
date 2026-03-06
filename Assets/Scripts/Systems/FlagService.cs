using System;
using System.Collections.Generic;

namespace BlackLedger.Systems
{
    public sealed class FlagService
    {
        private readonly HashSet<string> flags = new(StringComparer.OrdinalIgnoreCase);

        public event Action FlagsChanged;

        public bool HasFlag(string flag)
        {
            if (string.IsNullOrWhiteSpace(flag))
            {
                return true;
            }

            return flags.Contains(flag);
        }

        public bool GrantFlag(string flag)
        {
            if (string.IsNullOrWhiteSpace(flag))
            {
                return false;
            }

            bool added = flags.Add(flag);
            if (added)
            {
                FlagsChanged?.Invoke();
            }

            return added;
        }

        public void Import(IEnumerable<string> importedFlags)
        {
            flags.Clear();
            if (importedFlags != null)
            {
                foreach (string flag in importedFlags)
                {
                    if (!string.IsNullOrWhiteSpace(flag))
                    {
                        flags.Add(flag);
                    }
                }
            }

            FlagsChanged?.Invoke();
        }

        public List<string> Export()
        {
            return new List<string>(flags);
        }
    }
}
