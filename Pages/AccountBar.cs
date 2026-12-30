using Microsoft.Playwright;
using static Microsoft.Playwright.Assertions;

namespace EcommerceTests.Pages;

/// <summary>
/// Navigation-bar account controls shared by every store page: Sign up and Log in modals, the welcome
/// link, Log out and the Contact modal. The store reloads the page after a successful login.
/// JS alerts are captured by the Hooks dialog handler; callers read them through ScenarioState.
/// </summary>
public class AccountBar : BasePage
{
    public AccountBar(IPage page) : base(page)
    {
    }

    public ILocator SignUpLink => Page.Locator("#signin2");
    public ILocator LogInLink => Page.Locator("#login2");
    public ILocator LogOutLink => Page.Locator("#logout2");
    public ILocator Welcome => Page.Locator("#nameofuser");
    public ILocator SignUpModal => Page.Locator("#signInModal");
    public ILocator LogInModal => Page.Locator("#logInModal");
    public ILocator ContactModal => Page.Locator("#exampleModal");

    /// <summary>Opens the Sign up modal and submits the form. The modal closes itself on success.</summary>
    public async Task SignUpAsync(string username, string password)
    {
        await WaitForNoOpenModalAsync();
        await SignUpLink.ClickAsync();
        await Expect(SignUpModal).ToBeVisibleAsync();
        await Page.Locator("#sign-username").FillAsync(username);
        await Page.Locator("#sign-password").FillAsync(password);
        await SignUpModal.Locator("button.btn-primary").ClickAsync();
    }

    /// <summary>Opens the Log in modal and submits the form. Success reloads the page; failure raises an alert.</summary>
    public async Task LogInAsync(string username, string password)
    {
        await WaitForNoOpenModalAsync();
        await LogInLink.ClickAsync();
        await Expect(LogInModal).ToBeVisibleAsync();
        await Page.Locator("#loginusername").FillAsync(username);
        await Page.Locator("#loginpassword").FillAsync(password);
        await LogInModal.Locator("button.btn-primary").ClickAsync();
    }

    /// <summary>
    /// Bootstrap ignores a "show" while the previous modal is still fading out, and the alert that follows a
    /// sign-up fires mid-transition. The body keeps "modal-open" until the fade has finished, so wait for that.
    /// </summary>
    private async Task WaitForNoOpenModalAsync()
    {
        await Page.WaitForFunctionAsync("() => !document.body.classList.contains('modal-open')");
    }

    public async Task CloseModalAsync(ILocator modal)
    {
        await modal.Locator("button.close").ClickAsync();
        await Expect(modal).ToBeHiddenAsync();
    }

    public async Task LogOutAsync()
    {
        await LogOutLink.ClickAsync();
        await Expect(LogInLink).ToBeVisibleAsync();
    }

    /// <summary>Opens the Contact modal, fills it in and sends. The thank-you alert is captured by the hooks.</summary>
    public async Task SendContactMessageAsync(string email, string name, string message)
    {
        await Page.Locator("a[data-target='#exampleModal']").ClickAsync();
        await Expect(ContactModal).ToBeVisibleAsync();
        await Page.Locator("#recipient-email").FillAsync(email);
        await Page.Locator("#recipient-name").FillAsync(name);
        await Page.Locator("#message-text").FillAsync(message);
        await ContactModal.Locator("button.btn-primary").ClickAsync();
    }

    /// <summary>The link or button that opens a pop-up form, by the name used in the feature files.</summary>
    private ILocator Opener(string form) => form switch
    {
        "Sign up" => SignUpLink,
        "Log in" => LogInLink,
        "Contact" => Page.Locator("a[data-target='#exampleModal']"),
        "Place order" => Page.Locator("button[data-target='#orderModal']"),
        _ => throw new ArgumentException($"Unknown form: {form}")
    };

    public ILocator Form(string form) => form switch
    {
        "Sign up" => SignUpModal,
        "Log in" => LogInModal,
        "Contact" => ContactModal,
        "Place order" => Page.Locator("#orderModal"),
        _ => throw new ArgumentException($"Unknown form: {form}")
    };

    /// <summary>Opens a pop-up form and waits until its fade-in has finished, so its buttons can be clicked.</summary>
    public async Task OpenFormAsync(string form)
    {
        await WaitForNoOpenModalAsync();
        await Opener(form).ClickAsync();
        await Expect(Form(form)).ToBeVisibleAsync();
        await Expect(Form(form)).ToHaveCSSAsync("opacity", "1");
    }

    public ILocator FormTitle(string form) => Form(form).Locator(".modal-title");

    /// <summary>The labels of the form's input fields, in order. The order form's running total is not an input.</summary>
    public async Task<List<string>> FormLabelsAsync(string form)
    {
        var labels = await Form(form).Locator("label").AllInnerTextsAsync();
        return labels.Select(l => l.Trim()).Where(l => l.Length > 0 && !l.StartsWith("Total")).ToList();
    }

    /// <summary>Presses the form's main button without filling anything in. The alert is captured by the hooks.</summary>
    public async Task SubmitFormBlankAsync(string form)
    {
        await Form(form).Locator("button.btn-primary").ClickAsync();
    }

    /// <summary>Closes the form with the Close button in its footer.</summary>
    public async Task CloseFormAsync(string form)
    {
        await Form(form).Locator(".modal-footer button.btn-secondary").ClickAsync();
        await Expect(Form(form)).ToBeHiddenAsync();
    }
}
