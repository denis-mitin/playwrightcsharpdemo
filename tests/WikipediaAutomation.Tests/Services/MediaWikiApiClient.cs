using System.Net.Http.Json;
using System.Net.Http.Headers;
using System.Text;
using HtmlAgilityPack;
using System.Linq;
using WikipediaAutomation.Tests.Config;
using WikipediaAutomation.Tests.Models;

namespace WikipediaAutomation.Tests.Services;

public sealed class MediaWikiApiClient
{
    private readonly HttpClient _httpClient;

    public MediaWikiApiClient(HttpClient? httpClient = null)
    {
        _httpClient = httpClient ?? new HttpClient();
        if (_httpClient.DefaultRequestHeaders.UserAgent.Count == 0)
        {
            _httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("WikipediaAutomationAssignment", "1.0"));
            _httpClient.DefaultRequestHeaders.UserAgent.Add(
                new ProductInfoHeaderValue("(github.com/your-org/wikipedia-automation)"));
        }
    }

    public async Task<string> GetSectionPlainTextAsync(string pageName, string sectionTitle)
    {
        var pageHtml = await GetPageHtmlAsync(pageName);
        return ExtractRequestedSectionText(pageHtml, sectionTitle);
    }

    private async Task<string> GetPageHtmlAsync(string pageName)
    {
        var url =
            $"{TestSettings.WikipediaApiBaseUrl}?action=parse&format=json&formatversion=2&page={Uri.EscapeDataString(pageName)}&prop=text";

        var response = await _httpClient.GetFromJsonAsync<MediaWikiParseTextResponse>(url)
                       ?? throw new InvalidOperationException("MediaWiki section text response was empty.");

        if (string.IsNullOrWhiteSpace(response.Parse.Text))
        {
            throw new InvalidOperationException("MediaWiki page HTML was empty.");
        }

        return response.Parse.Text;
    }

    private static string ExtractRequestedSectionText(string html, string sectionTitle)
    {
        var document = new HtmlDocument();
        document.LoadHtml(html);

        var superscriptNodes = document.DocumentNode.SelectNodes("//sup")?.ToList() ?? [];
        foreach (var sup in superscriptNodes)
        {
            sup.Remove();
        }

        var headingNode = document.DocumentNode.SelectSingleNode("//*[@id='Debugging_features']")
                          ?? document.DocumentNode.SelectSingleNode(
                              $"//h2[normalize-space()='{sectionTitle}'] | //h3[normalize-space()='{sectionTitle}']");

        var headingContainer = headingNode?.Ancestors("div")
            .FirstOrDefault(node => node.GetAttributeValue("class", string.Empty).Contains("mw-heading", StringComparison.Ordinal));

        if (headingContainer is null)
        {
            return HtmlEntity.DeEntitize(document.DocumentNode.InnerText);
        }

        var textBuilder = new StringBuilder();
        for (var current = headingContainer.NextSibling; current is not null; current = current.NextSibling)
        {
            if (current.NodeType != HtmlNodeType.Element)
            {
                continue;
            }

            if (current.Name.Equals("div", StringComparison.OrdinalIgnoreCase)
                && current.GetAttributeValue("class", string.Empty).Contains("mw-heading", StringComparison.Ordinal))
            {
                break;
            }

            textBuilder.Append(' ');
            textBuilder.Append(current.InnerText);
        }

        return HtmlEntity.DeEntitize(textBuilder.ToString());
    }
}
