using WikipediaAutomation.Tests.Base;
using WikipediaAutomation.Tests.Pages;

namespace WikipediaAutomation.Tests.Tests;

[TestFixture]
public sealed class Task3ColorBetaDarkModeTests : TestBase
{
    [Test]
    public async Task AppearanceColorBeta_WhenSetToDark_ShouldApplyDarkTheme()
    {
        var wikiPage = new WikipediaPage(Page);
        await wikiPage.NavigateAsync();

        await wikiPage.SwitchToDarkColorThemeAsync();

        var isDarkThemeApplied = await wikiPage.IsDarkThemeAppliedAsync();
        Assert.That(isDarkThemeApplied, Is.True, "Expected dark theme class to be applied on html element.");
    }
}
