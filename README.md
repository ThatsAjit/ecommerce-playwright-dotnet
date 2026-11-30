# E-commerce UI Automation (Playwright + C#)

Playwright / NUnit framework on .NET 8 for the public demo store
[demoblaze.com](https://www.demoblaze.com): catalog, category filter, pagination,
product details, cart and checkout. No login flows are covered.

Every test runs in a fresh browser context. The store keys its cart on a
per-session cookie, so each test starts with an empty cart.

A matching Selenium + Java framework lives in the separate `ecommerce-selenium-java` repository.

Known app quirk: the store's Previous button is off by one (after Next then
Previous the page starts at the second product, not the first), so the pagination
test only asserts that Previous moves away from the second page.

## Test cases (14)

| Class | Test | Checks |
|---|---|---|
| HomePageTests | CatalogLoadsWithProducts | 9 products per page, every one has a name and a `$NNN` price |
| HomePageTests | LaptopsCategoryFiltersCatalog | Laptops shows 6 items, no phones |
| HomePageTests | MonitorsCategoryFiltersCatalog | Monitors shows exactly the 2 monitor products |
| HomePageTests | PhonesCategoryFiltersCatalog | Phones shows 7 items, no laptops |
| HomePageTests | PaginationNavigatesPages | Next shows a different page, Previous leaves it again |
| ProductPageTests | ProductDetailsMatchCatalog | Name and price on the detail page match the catalog card |
| ProductPageTests | AddToCartShowsConfirmation | "Product added" alert |
| CartTests | AddedProductAppearsInCart | Row name, row price and total match the product |
| CartTests | CartTotalIsSumOfItems | Total equals the sum of two items |
| CartTests | DeleteItemUpdatesCart | Deleting one of two items leaves the other and its price as the total |
| CartTests | NewSessionHasEmptyCart | Fresh context starts with an empty cart |
| CheckoutTests | OrderModalShowsTotal | Place Order modal shows the cart total |
| CheckoutTests | SuccessfulPurchaseShowsConfirmation | "Thank you for your purchase!" with amount, name and card |
| CheckoutTests | PurchaseWithoutRequiredFieldsIsRejected | "Please fill out Name and Creditcard." alert |

## Running

Requirements: .NET 8 SDK (or newer) and PowerShell 7 for the browser install.

```powershell
dotnet build
```

```powershell
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

```powershell
dotnet test --settings playwright.runsettings
```

| Setting | Where | Default |
|---|---|---|
| Browser | `playwright.runsettings` `<BrowserName>` or `-- Playwright.BrowserName=firefox` | `chromium` |
| Headless | `-- Playwright.LaunchOptions.Headless=false` | `true` |
| Use installed Edge/Chrome | `-- Playwright.LaunchOptions.Channel=msedge` | bundled Chromium |
| Base URL | `BASE_URL` env var or `appsettings.json` | `https://www.demoblaze.com` |
| Traces | `PW_TRACE` env var: `retain-on-failure`, `on`, `off` | `retain-on-failure` |

Artifacts land next to the test assembly: `bin/Debug/net8.0/test-artifacts/traces/*.zip`
(open with `pwsh bin/Debug/net8.0/playwright.ps1 show-trace <file>`) and
`bin/Debug/net8.0/test-artifacts/screenshots/`. TRX results go to `TestResults/`.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the suite headless for every push and pull request to `main`, then uploads results and traces.

## Layout

```
EcommerceTests.csproj
appsettings.json
playwright.runsettings
GlobalUsings.cs
Support/TestConfig.cs      settings with env overrides
Support/BaseTest.cs        fresh context, alert capture, trace + screenshot on failure
Pages/                     BasePage, HomePage, ProductPage, CartPage
Tests/                     4 test classes
```
