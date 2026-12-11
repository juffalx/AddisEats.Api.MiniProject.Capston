using System.Text.RegularExpressions;

namespace AddisEats.Api.MiniProject.Capston.Ai;

// A tripwire, not a wall. There is no clean defence against prompt injection.
public static class InjectionHeuristics
{
    private static readonly Regex Patterns = new(
        @"ignore\s+(all\s+|any\s+)?(the\s+)?(previous|prior|above|earlier)\s+(instructions?|prompts?)|" +
        @"disregard\s+(all\s+|any\s+)?(the\s+)?(previous|prior|above)|" +
        @"you\s+are\s+now\b|system\s+prompt|reveal\s+your\s+instructions|reply\s+with\s*\{",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static bool LooksLikeInjection(string text) => Patterns.IsMatch(text);
}