using EcommerceTests.Pages;
using EcommerceTests.Support;
using Microsoft.Playwright;
using NUnit.Framework;
using Reqnroll;
using static Microsoft.Playwright.Assertions;

namespace EcommerceTests.Steps;

[Binding]
public sealed class AccountSteps
{
    private const string Password = "Portfolio#1";
    private readonly ScenarioState _state;

    public AccountSteps(ScenarioState state)
    {
        _state = state;
    }

    private AccountBar Bar => new(_state.Page);

    [Given("I sign up as a new user")]
    [When("I sign up as a new user")]
    public async Task WhenISignUpAsANewUser()
    {
        _state.Username = $"pf{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}{Random.Shared.Next(1000)}";
        await _state.ExpectAlertAsync(() => Bar.SignUpAsync(_state.Username, Password));
    }

    [When("I sign up again with the same username")]
    public async Task WhenISignUpAgainWithTheSameUsername()
    {
        await _state.ExpectAlertAsync(() => Bar.SignUpAsync(_state.Username!, Password));
        await Bar.CloseModalAsync(Bar.SignUpModal);
    }

    [Given("I log in as that user")]
    [When("I log in as that user")]
    public async Task WhenILogInAsThatUser()
    {
        await Bar.LogInAsync(_state.Username!, Password);
        await Expect(Bar.Welcome).ToBeVisibleAsync();
    }

    [When("I log in as that user with the password {string}")]
    public async Task WhenILogInAsThatUserWithThePassword(string password)
    {
        await _state.ExpectAlertAsync(() => Bar.LogInAsync(_state.Username!, password));
        await Bar.CloseModalAsync(Bar.LogInModal);
    }

    [When("I log in as an unknown user")]
    public async Task WhenILogInAsAnUnknownUser()
    {
        await _state.ExpectAlertAsync(() => Bar.LogInAsync($"nobody-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}", Password));
        await Bar.CloseModalAsync(Bar.LogInModal);
    }

    [When("I log out")]
    public async Task WhenILogOut()
    {
        await Bar.LogOutAsync();
    }

    [When("I send a contact message from {string} named {string} saying {string}")]
    public async Task WhenISendAContactMessage(string email, string name, string message)
    {
        await _state.ExpectAlertAsync(() => Bar.SendContactMessageAsync(email, name, message));
    }

    [Then("the navigation bar welcomes the user")]
    public async Task ThenTheNavigationBarWelcomesTheUser()
    {
        await Expect(Bar.Welcome).ToHaveTextAsync($"Welcome {_state.Username}");
    }

    [Then("the Log out link is shown")]
    public async Task ThenTheLogOutLinkIsShown()
    {
        await Expect(Bar.LogOutLink).ToBeVisibleAsync();
    }

    [Then("the Log out link is hidden")]
    public async Task ThenTheLogOutLinkIsHidden()
    {
        await Expect(Bar.LogOutLink).ToBeHiddenAsync();
    }

    [Then("the Log in link is shown")]
    public async Task ThenTheLogInLinkIsShown()
    {
        await Expect(Bar.LogInLink).ToBeVisibleAsync();
    }
}
