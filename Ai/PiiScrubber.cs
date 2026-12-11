using System.Text.RegularExpressions;

namespace AddisEats.Api.MiniProject.Capston.Ai;

public static class PiiScrubber
{
    private static readonly Regex Phone = new(
        @"(?<!\d)(?:\+?251|0)[\s\-]?[79](?:[\s\-]?\d){8}(?!\d)", RegexOptions.Compiled);

    private static readonly Regex Email = new(
        @"[A-Za-z0-9._%+\-]+@[A-Za-z0-9.\-]+\.[A-Za-z]{2,}", RegexOptions.Compiled);

    private static readonly Regex LongNumber = new(
        @"(?<!\d)\d{9,}(?!\d)", RegexOptions.Compiled);

    public static string Scrub(string text, IEnumerable<string?>? knownValues = null)
    {
        var result = text;

        foreach (var value in knownValues ?? Enumerable.Empty<string?>())
        {
            if (!string.IsNullOrWhiteSpace(value) && value.Trim().Length >= 4)
                result = Regex.Replace(result, Regex.Escape(value.Trim()), "[removed]", RegexOptions.IgnoreCase);
        }

        result = Email.Replace(result, "[email]");
        result = Phone.Replace(result, "[phone]");
        result = LongNumber.Replace(result, "[number]");

        return result;
    }
}