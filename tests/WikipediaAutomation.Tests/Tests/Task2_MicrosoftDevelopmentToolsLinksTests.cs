using WikipediaAutomation.Tests.Base;
using WikipediaAutomation.Tests.Pages;

namespace WikipediaAutomation.Tests.Tests;

[TestFixture]
public sealed class Task2MicrosoftDevelopmentToolsLinksTests : TestBase
{
    [Test]
    public async Task MicrosoftDevelopmentTools_AllTechnologyNames_ShouldBeLinks()
    {
        var wikiPage = new WikipediaPage(Page);
        await wikiPage.NavigateAsync();

        var itemsWithoutLinks = await wikiPage.GetMicrosoftTechnologyItemsWithoutLinksAsync();

        Assert.That(
            itemsWithoutLinks,
            Is.Empty,
            $"These technology names were not links: {string.Join(", ", itemsWithoutLinks)}");
    }
}
