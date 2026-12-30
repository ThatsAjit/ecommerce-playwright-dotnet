# E-commerce UI Automation (Playwright + C#, Reqnroll BDD)

Playwright / Reqnroll / NUnit framework on .NET 8 for the public demo store
[demoblaze.com](https://www.demoblaze.com): catalog, category filter, pagination,
product details, cart and checkout. No login flows are covered.

Scenarios are written in Gherkin under `Features/`. Step definitions drive Page
Objects, and a per-scenario `ScenarioState` (Reqnroll context injection) carries
state between steps. Reqnroll is the open-source successor of SpecFlow with the
same bindings and project model.

One browser is launched per test run and every scenario gets its own browser
context (fresh cookies). The store keys its cart on a per-session cookie, so each
scenario starts with an empty cart.

A matching Selenium + Java (Cucumber BDD) framework lives in the separate `ecommerce-selenium-java` repository.

Known app quirk: the store's Previous button is off by one (after Next then
Previous the page starts at the second product, not the first), so the pagination
scenario only asserts that Previous moves away from the second page.

## Features and scenarios (38)

| Feature (tag) | Scenario |
|---|---|
| catalog (`@catalog`) | Catalog loads with a page of products |
| catalog | Filtering by category shows only that category (Laptops, Monitors) |
| catalog | Filtering by Phones shows only phones |
| catalog | Next and Previous move between catalog pages |
| product (`@product`) | Product page shows the same name and price as the catalog card |
| product | Adding a product shows a confirmation alert |
| cart (`@cart`) | A product added from its detail page appears in the cart |
| cart | Cart total is the sum of all items added |
| cart | Deleting an item removes it and updates the total |
| cart | A fresh session has an empty cart |
| checkout (`@checkout`) | Place Order modal shows the cart total |
| checkout | Completing the order form shows a purchase confirmation |
| checkout | Purchase without name and card is rejected |
| account (`@account`) | Signing up a new user shows a success alert |
| account | Signing up with a username that is taken is rejected |
| account | Logging in greets the user and offers Log out |
| account | Logging in with the wrong password is rejected |
| account | Logging in as an unknown user is rejected |
| account | Logging out brings back the Log in link |
| account | The contact form thanks the sender |
| storefront (`@storefront`) | The category menu lists phones, laptops and monitors |
| storefront | The carousel rotates through three slides |
| storefront | A visitor sees the full navigation bar |
| storefront | The footer shows the shop's story and contact details |
| storefront | The About us link opens the video modal |
| storefront | An empty cart still shows its column headings |
| storefront | The Home link leads from a product back to the catalog |
| forms (`@forms`) | The Sign up form asks for a username and a password |
| forms | The Log in form asks for a username and a password |
| forms | The Contact form asks for an e-mail, a name and a message |
| forms | The Place order form asks for the buyer and card details |
| forms | Signing up with a blank form is rejected |
| forms | Logging in with a blank form is rejected |
| forms | The <form> form closes with its Close button |
| forms | The cart is empty again after a completed purchase |

## Running

Requirements: .NET 8 SDK (or newer) and PowerShell 7 for the browser install.

```powershell
dotnet build
```

```powershell
pwsh bin/Debug/net8.0/playwright.ps1 install chromium
```

```powershell
dotnet test
```

Run one feature by tag (Reqnroll maps tags to NUnit categories):

```powershell
dotnet test --filter "TestCategory=cart"
```

| Setting | Env var | Default (appsettings.json) |
|---|---|---|
| Browser | `BROWSER` | `chromium` (`firefox`, `webkit`, or a channel such as `chrome`, `msedge`) |
| Headless | `HEADLESS` | `true` |
| Base URL | `BASE_URL` | `https://www.demoblaze.com` |
| Traces | `PW_TRACE` | `retain-on-failure` (`on`, `off`) |

```powershell
$env:BROWSER="msedge"; $env:HEADLESS="false"; dotnet test
```

Artifacts land next to the test assembly: `bin/Debug/net8.0/test-artifacts/traces/*.zip`
(open with `pwsh bin/Debug/net8.0/playwright.ps1 show-trace <file>`) and
`bin/Debug/net8.0/test-artifacts/screenshots/`. TRX results go to `TestResults/`
when `--logger trx` is passed.

## Continuous integration

`.github/workflows/ui-tests.yml` builds, installs Chromium and runs the scenarios headless for every push and pull request to `main`, then uploads results and traces.

## Layout

```
EcommerceTests.csproj
appsettings.json
reqnroll.json
GlobalUsings.cs
Features/                  catalog, product, cart, checkout, account .feature files
Steps/                     CatalogSteps, ProductSteps, CartSteps, CheckoutSteps
Support/Hooks.cs           browser per run, context per scenario, trace + screenshot on failure
Support/ScenarioState.cs   state shared between steps, alert capture
Support/TestConfig.cs      settings with env overrides
Pages/                     BasePage, HomePage, ProductPage, CartPage
```
