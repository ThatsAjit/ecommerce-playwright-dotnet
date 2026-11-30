@cart
Feature: Shopping cart
  As a shopper
  I want the cart to reflect what I added
  So that I pay the right total

  Scenario: A product added from its detail page appears in the cart
    Given I open the store
    When I add the product "Samsung galaxy s6" to the cart
    And I open the cart
    Then the cart contains only "Samsung galaxy s6"
    And each cart row shows the product's listed price
    And the cart total equals the sum of the item prices

  Scenario: Cart total is the sum of all items added
    Given I open the store
    When I add the product "Samsung galaxy s6" to the cart
    And I add the product "Nokia lumia 1520" to the cart
    And I open the cart
    Then the cart has 2 items
    And the cart total equals the sum of the item prices

  Scenario: Deleting an item removes it and updates the total
    Given I open the store
    And I add the product "Samsung galaxy s6" to the cart
    And I add the product "Nokia lumia 1520" to the cart
    And I open the cart
    When I delete "Samsung galaxy s6" from the cart
    Then the cart contains only "Nokia lumia 1520"
    And the cart total equals the sum of the item prices

  Scenario: A fresh session has an empty cart
    Given I open the store
    When I open the cart
    Then the cart is empty
