using Microsoft.Playwright;
using WikipediaAutomation.Tests;

namespace WikipediaAutomation.Tests.Base;

public abstract class TestBase
{
    protected IBrowserContext Context { get; private set; } = null!;
    protected IPage Page { get; private set; } = null!;

    [SetUp]
    public async Task SetUpAsync()
    {
        Context = await PlaywrightSession.Browser.NewContextAsync(new BrowserNewContextOptions
        {
            ViewportSize = new ViewportSize { Width = 1600, Height = 1000 }
        });

        Page = await Context.NewPageAsync();
    }

    [TearDown]
    public async Task TearDownAsync()
    {
        if (Context is not null)
        {
            await Context.CloseAsync();
        }
    }
}
