@product
Feature: Product details
  As a shopper
  I want to open a product and add it to my cart
  So that I can buy it

  Scenario: Product page shows the same name and price as the catalog card
    Given I open the store
    When I open the first product
    Then the product name and price match the catalog card
    And the product description is shown

  Scenario: Adding a product shows a confirmation alert
    Given I open the store
    When I open the product "Nexus 6"
    And I add it to the cart
    Then I see the alert "Product added"
