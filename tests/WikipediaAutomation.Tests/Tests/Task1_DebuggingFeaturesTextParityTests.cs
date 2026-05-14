using WikipediaAutomation.Tests.Base;
using WikipediaAutomation.Tests.Config;
using WikipediaAutomation.Tests.Pages;
using WikipediaAutomation.Tests.Services;
using WikipediaAutomation.Tests.Utils;

namespace WikipediaAutomation.Tests.Tests;

[TestFixture]
public sealed class Task1DebuggingFeaturesTextParityTests : TestBase
{
    [Test]
    public async Task DebuggingFeatures_UiAndApiUniqueWordCount_ShouldMatch()
    {
        var wikiPage = new WikipediaPage(Page);
        await wikiPage.NavigateAsync();

        var uiText = await wikiPage.GetDebuggingFeaturesTextAsync();

        using var httpClient = new HttpClient();
        var apiClient = new MediaWikiApiClient(httpClient);
        var apiText = await apiClient.GetSectionPlainTextAsync(TestSettings.TargetPageName, TestSettings.TargetSectionTitle);

        var uiUniqueWords = TextNormalizer.UniqueWords(uiText);
        var apiUniqueWords = TextNormalizer.UniqueWords(apiText);

        Assert.That(
            uiUniqueWords.Count,
            Is.EqualTo(apiUniqueWords.Count),
            $"Unique word count mismatch. UI={uiUniqueWords.Count}, API={apiUniqueWords.Count}");
    }
}
