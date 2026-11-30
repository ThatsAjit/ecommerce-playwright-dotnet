@catalog
Feature: Product catalog
  As a shopper
  I want to browse the store front by category and page
  So that I can find products

  Scenario: Catalog loads with a page of products
    Given I open the store
    Then I see 9 products on the page
    And every product shows a name and a price

  Scenario Outline: Filtering by category shows only that category
    Given I open the store
    When I select the "<category>" category
    Then I see <count> products on the page
    And the catalog contains "<includes>"
    But the catalog does not contain "<excludes>"

    Examples:
      | category | count | includes      | excludes          |
      | Laptops  | 6     | MacBook Pro   | Samsung galaxy s6 |
      | Monitors | 2     | ASUS Full HD  | MacBook Pro       |

  Scenario: Filtering by Phones shows only phones
    Given I open the store
    And I select the "Laptops" category
    When I select the "Phones" category
    Then I see 7 products on the page
    And the catalog contains "Samsung galaxy s6"
    But the catalog does not contain "MacBook Pro"

  Scenario: Next and Previous move between catalog pages
    Given I open the store
    When I go to the next page
    Then I see a different page of products
    When I go to the previous page
    Then I no longer see the second page of products
