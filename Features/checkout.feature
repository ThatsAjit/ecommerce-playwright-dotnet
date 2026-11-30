@checkout
Feature: Checkout
  As a shopper
  I want to place an order from my cart
  So that my purchase is confirmed

  Background:
    Given I open the store
    And I add the product "Nexus 6" to the cart
    And I open the cart

  Scenario: Place Order modal shows the cart total
    When I click Place Order
    Then the order form shows the cart total

  Scenario: Completing the order form shows a purchase confirmation
    When I click Place Order
    And I fill the order form with:
      | name    | Test User        |
      | country | USA              |
      | city    | Austin           |
      | card    | 4111111111111111 |
      | month   | 12               |
      | year    | 2027             |
    And I click Purchase
    Then I see the purchase confirmation "Thank you for your purchase!"
    And the confirmation shows the cart total, "Test User" and card "4111111111111111"
    When I confirm the purchase
    Then I am back on the store front

  Scenario: Purchase without name and card is rejected
    When I click Place Order
    And I click Purchase
    Then I see the alert "Please fill out Name and Creditcard."
