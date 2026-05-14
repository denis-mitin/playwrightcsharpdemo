using System.Text.Json.Serialization;

namespace WikipediaAutomation.Tests.Models;

public sealed class MediaWikiParseTextResponse
{
    [JsonPropertyName("parse")]
    public ParseTextResult Parse { get; init; } = new();
}

public sealed class ParseTextResult
{
    [JsonPropertyName("text")]
    public string Text { get; init; } = string.Empty;
}
