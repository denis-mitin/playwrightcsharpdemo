using System.Text.RegularExpressions;
using Microsoft.Playwright;
using WikipediaAutomation.Tests.Config;

namespace WikipediaAutomation.Tests.Pages;

public sealed partial class WikipediaPage
{
    private readonly IPage _page;

    public WikipediaPage(IPage page)
    {
        _page = page;
    }

    public Task NavigateAsync()
    {
        return _page.GotoAsync(TestSettings.WikipediaPageUrl, new PageGotoOptions
        {
            WaitUntil = WaitUntilState.NetworkIdle
        });
    }

    public async Task<string> GetDebuggingFeaturesTextAsync()
    {
        var heading = _page.Locator("h3#Debugging_features");
        await heading.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

        return await heading.EvaluateAsync<string>(@"element => {
            const wrapper = element.closest('div.mw-heading');
            if (!wrapper) return '';

            let text = '';
            let current = wrapper.nextElementSibling;
            while (current) {
                if (current.matches('div.mw-heading')) break;
                text += ' ' + (current.textContent || '');
                current = current.nextElementSibling;
            }

            return text;
        }");
    }

    public async Task<IReadOnlyList<string>> GetMicrosoftTechnologyItemsWithoutLinksAsync()
    {
        var navbox = _page.Locator("div.navbox:has(div:has-text('Microsoft development tools'))").First;
        await navbox.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
        await navbox.ScrollIntoViewIfNeededAsync();

        var technologyItems = navbox.Locator("td.navbox-list-with-group li");
        var count = await technologyItems.CountAsync();
        var missingLinkItems = new List<string>();

        for (var i = 0; i < count; i++)
        {
            var item = technologyItems.Nth(i);
            var itemText = NormalizeWhitespace(await item.InnerTextAsync());
            if (string.IsNullOrWhiteSpace(itemText))
            {
                continue;
            }

            var linkCount = await item.Locator("a[href]").CountAsync();
            if (linkCount == 0)
            {
                missingLinkItems.Add(itemText);
            }
        }

        return missingLinkItems;
    }

    public async Task SwitchToDarkColorThemeAsync()
    {
        await EnsureAppearancePanelVisibleAsync();

        var darkThemeSelectors = new[]
        {
            "#skin-client-pref-skin-theme-value-night",
            "input[name='skin-client-pref-skin-theme-group'][value='night']",
            "#skin-theme-clientpref-night",
            "input[name='skin-theme'][value='night']",
            "#vector-appearance input[type='radio'][value='night']",
            "label:has-text('Dark') input[type='radio']"
        };

        var darkOption = await FindFirstVisibleLocatorAsync(darkThemeSelectors)
                         ?? throw new InvalidOperationException("Could not find the Dark theme option in Appearance settings.");

        await darkOption.CheckAsync(new LocatorCheckOptions { Force = true });

        await _page.WaitForFunctionAsync("() => document.documentElement.className.includes('skin-theme-clientpref-night')");
    }

    public async Task<bool> IsDarkThemeAppliedAsync()
    {
        var htmlClass = await _page.Locator("html").GetAttributeAsync("class");
        return htmlClass?.Contains("skin-theme-clientpref-night", StringComparison.Ordinal) == true;
    }

    private async Task EnsureAppearancePanelVisibleAsync()
    {
        var darkOption = await FindFirstVisibleLocatorAsync(new[]
        {
            "#skin-client-pref-skin-theme-value-night",
            "input[name='skin-client-pref-skin-theme-group'][value='night']",
            "#skin-theme-clientpref-night",
            "input[name='skin-theme'][value='night']",
            "label:has-text('Dark') input[type='radio']"
        });

        if (darkOption is not null)
        {
            return;
        }

        var toggleCandidates = new[]
        {
            "#vector-appearance-dropdown-label",
            "label[for='vector-appearance-dropdown-checkbox']"
        };

        var toggle = await FindFirstVisibleLocatorAsync(toggleCandidates)
                     ?? throw new InvalidOperationException("Could not find the Appearance toggle.");

        await toggle.ClickAsync();

        await _page.Locator("text=Color").First.WaitForAsync(new LocatorWaitForOptions
        {
            State = WaitForSelectorState.Visible,
            Timeout = 10_000
        });
    }

    private async Task<ILocator?> FindFirstVisibleLocatorAsync(IEnumerable<string> selectors)
    {
        foreach (var selector in selectors)
        {
            var locator = _page.Locator(selector).First;
            if (await locator.CountAsync() == 0)
            {
                continue;
            }

            if (await locator.IsVisibleAsync())
            {
                return locator;
            }
        }

        return null;
    }

    private static string NormalizeWhitespace(string value)
    {
        return MultiSpaceRegex().Replace(value, " ").Trim();
    }

    [GeneratedRegex("\\s+")]
    private static partial Regex MultiSpaceRegex();
}
