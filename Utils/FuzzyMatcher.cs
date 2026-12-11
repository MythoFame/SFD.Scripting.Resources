using SFDGameScriptInterface;

namespace SFD.Scripting.Resources;

public partial class GameScript : GameScriptInterfaceExtended
{
    /// <summary>
    /// Resolves names with fuzzy matching: exact (case-insensitive), then unique
    /// prefix, then unique substring. Returns null when nothing matches
    /// unambiguously; suggestions holds close candidates then. Follows the
    /// CommandsPlusPlus helper pattern (exact parse first, so every previously
    /// accepted input keeps working).
    /// </summary>
    public static class FuzzyMatcher
    {
        private const int MAX_SUGGESTIONS = 5;

        public static string Resolve(IEnumerable<string> candidates, string input, out string[] suggestions)
        {
            suggestions = [];

            if (string.IsNullOrEmpty(input))
                return null;

            string[] names = [.. candidates];

            if (names.Length == 0)
                return null;

            string exact = names.FirstOrDefault(n => string.Equals(n, input, StringComparison.OrdinalIgnoreCase));

            if (exact != null)
                return exact;

            string[] starts = [.. names.Where(n => n.StartsWith(input, StringComparison.OrdinalIgnoreCase))];

            if (starts.Length == 1)
                return starts[0];

            string[] matches = starts.Length > 1 ? starts
                : [.. names.Where(n => n.Contains(input, StringComparison.OrdinalIgnoreCase))];

            if (matches.Length == 1)
                return matches[0];

            suggestions = matches;

            return null;
        }

        /// <summary>
        /// Formats suggestions as a "Did you mean ...?" message.
        /// </summary>
        public static string DidYouMean(string[] suggestions) =>
            suggestions.Length <= MAX_SUGGESTIONS
                ? $"Did you mean {string.Join(", ", suggestions)}?"
                : $"Did you mean {string.Join(", ", suggestions.Take(MAX_SUGGESTIONS))} and {suggestions.Length - MAX_SUGGESTIONS} more?";
    }
}
