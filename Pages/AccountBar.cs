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
}
