@account
Feature: Customer account and contact
  As a shopper
  I want to sign up, log in and contact the store
  So that I can shop with my own account

  Background:
    Given I open the store

  Scenario: Signing up a new user shows a success alert
    When I sign up as a new user
    Then I see the alert "Sign up successful."

  Scenario: Signing up with a username that is taken is rejected
    Given I sign up as a new user
    When I sign up again with the same username
    Then I see the alert "This user already exist."

  Scenario: Logging in greets the user and offers Log out
    Given I sign up as a new user
    When I log in as that user
    Then the navigation bar welcomes the user
    And the Log out link is shown

  Scenario: Logging in with the wrong password is rejected
    Given I sign up as a new user
    When I log in as that user with the password "not-the-password"
    Then I see the alert "Wrong password."

  Scenario: Logging in as an unknown user is rejected
    When I log in as an unknown user
    Then I see the alert "User does not exist."

  Scenario: Logging out brings back the Log in link
    Given I sign up as a new user
    And I log in as that user
    When I log out
    Then the Log in link is shown
    And the Log out link is hidden

  Scenario: The contact form thanks the sender
    When I send a contact message from "qa@example.com" named "QA Bot" saying "Hello from the portfolio suite"
    Then I see the alert "Thanks for the message!!"
