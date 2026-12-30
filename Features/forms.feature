@forms
Feature: Pop-up forms
  As a shopper
  I want the sign up, log in, contact and order forms to be clearly labelled and to tell me when I leave them blank
  So that I know what to enter and never send an empty form by mistake

  Scenario: The Sign up form asks for a username and a password
    Given I open the store
    When I open the "Sign up" form
    Then the form is titled "Sign up" and asks for:
      | Username: |
      | Password: |

  Scenario: The Log in form asks for a username and a password
    Given I open the store
    When I open the "Log in" form
    Then the form is titled "Log in" and asks for:
      | Username: |
      | Password: |

  Scenario: The Contact form asks for an e-mail, a name and a message
    Given I open the store
    When I open the "Contact" form
    Then the form is titled "New message" and asks for:
      | Contact Email: |
      | Contact Name:  |
      | Message:       |

  Scenario: The Place order form asks for the buyer and card details
    Given I open the store
    And I open the cart
    When I open the "Place order" form
    Then the form is titled "Place order" and asks for:
      | Name:        |
      | Country:     |
      | City:        |
      | Credit card: |
      | Month:       |
      | Year:        |

  Scenario: Signing up with a blank form is rejected
    Given I open the store
    When I open the "Sign up" form
    And I submit the "Sign up" form blank
    Then I see the alert "Please fill out Username and Password."

  Scenario: Logging in with a blank form is rejected
    Given I open the store
    When I open the "Log in" form
    And I submit the "Log in" form blank
    Then I see the alert "Please fill out Username and Password."

  Scenario Outline: The <form> form closes with its Close button
    Given I open the store
    When I open the "<form>" form
    And I close the "<form>" form
    Then the "<form>" form is hidden
    And the Log in link is shown

    Examples:
      | form    |
      | Sign up |
      | Log in  |
      | Contact |

  Scenario: The cart is empty again after a completed purchase
    Given I open the store
    And I add the product "Nexus 6" to the cart
    And I open the cart
    When I click Place Order
    And I fill the order form with:
      | name    | Test User        |
      | country | USA              |
      | city    | Austin           |
      | card    | 4111111111111111 |
      | month   | 12               |
      | year    | 2027             |
    And I click Purchase
    And I confirm the purchase
    Then my cart is empty when I open it again
