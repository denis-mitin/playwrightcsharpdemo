using System.Text.RegularExpressions;

namespace WikipediaAutomation.Tests.Utils;

public static partial class TextNormalizer
{
    private static readonly Regex NonLetterRegex = NonLetterCharacters();
    private static readonly Regex MultiSpaceRegex = MultiSpaceCharacters();

    public static string Normalize(string? raw)
    {
        if (string.IsNullOrWhiteSpace(raw))
        {
            return string.Empty;
        }

        var lower = raw.ToLowerInvariant();
        var onlyLettersAndSpaces = NonLetterRegex.Replace(lower, " ");
        return MultiSpaceRegex.Replace(onlyLettersAndSpaces, " ").Trim();
    }

    public static HashSet<string> UniqueWords(string? raw)
    {
        var normalized = Normalize(raw);
        if (string.IsNullOrWhiteSpace(normalized))
        {
            return [];
        }

        return normalized
            .Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .ToHashSet(StringComparer.Ordinal);
    }

    [GeneratedRegex("[^a-z\\s]", RegexOptions.Compiled)]
    private static partial Regex NonLetterCharacters();

    [GeneratedRegex("\\s+", RegexOptions.Compiled)]
    private static partial Regex MultiSpaceCharacters();
}
