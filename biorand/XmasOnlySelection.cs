#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;

namespace IntelOrca.Biohazard.BioRand
{
    /// <summary>
    /// Ticks only the "[XMAS]" entries of a list, and remembers the previous ticks
    /// so they can be restored.
    /// </summary>
    public class XmasOnlySelection
    {
        private Dictionary<string, bool>? _saved;

        public Dictionary<string, bool> Select(IReadOnlyDictionary<string, bool> current)
        {
            _saved = current.ToDictionary(x => x.Key, x => x.Value);
            return current.Keys.ToDictionary(x => x, x => x.StartsWith("[XMAS]", StringComparison.Ordinal));
        }

        public Dictionary<string, bool> Restore(IReadOnlyDictionary<string, bool> current)
        {
            var result = current.ToDictionary(
                x => x.Key,
                x => _saved != null && _saved.TryGetValue(x.Key, out var saved) ? saved : x.Value);
            Clear();
            return result;
        }

        public void Clear() => _saved = null;
    }
}
