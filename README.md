# Wikipedia Playwright Automation (C#)

Automation infrastructure assignment implemented with **C# + Playwright + NUnit**.

## Scope Covered

- Task 1: Extract **"Debugging features"** via UI + MediaWiki Parse API, normalize text, count unique words, and assert equality.
- Task 2: Via UI, validate all technology names in **"Microsoft development tools"** are text links.
- Task 3: Via UI, set **Color (beta)** to **Dark** and verify theme changed.

## Architecture

- `tests/WikipediaAutomation.Tests/Pages` - Page Objects
- `tests/WikipediaAutomation.Tests/Services` - API clients and external integrations
- `tests/WikipediaAutomation.Tests/Utils` - reusable text normalization and word counting
- `tests/WikipediaAutomation.Tests/Base` - shared Playwright lifecycle
- `tests/WikipediaAutomation.Tests/Tests` - assignment test cases
- `tests/WikipediaAutomation.Tests/Config` - test constants and URLs

## Prerequisites

- .NET SDK 8+ (tested with .NET 9)

## Run

```bash
dotnet restore WikipediaAutomation.sln
dotnet build WikipediaAutomation.sln -c Release
```

Install Playwright Chromium:

```bash
# macOS/Linux (PowerShell required)
pwsh tests/WikipediaAutomation.Tests/bin/Release/net9.0/playwright.ps1 install chromium

# fallback without PowerShell
cd tests/WikipediaAutomation.Tests/bin/Release/net9.0
./.playwright/node/darwin-arm64/node ./.playwright/package/cli.js install chromium
```

Run tests with HTML report:

```bash
dotnet test WikipediaAutomation.sln -c Release --no-build --logger "html;LogFileName=TestResults.html"
```

Report output:

- `tests/WikipediaAutomation.Tests/TestResults/TestResults.html`
