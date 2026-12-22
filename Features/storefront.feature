@storefront
Feature: Store front
  As a shopper
  I want the store front to show its categories, highlights and contact details
  So that I can find products and reach the shop

  Scenario: The category menu lists phones, laptops and monitors
    Given I open the store
    Then the category menu is headed "CATEGORIES" and lists:
      | Phones   |
      | Laptops  |
      | Monitors |

  Scenario: The carousel rotates through three slides
    Given I open the store
    Then the carousel has the slides:
      | First slide  |
      | Second slide |
      | Third slide  |

  Scenario: A visitor sees the full navigation bar
    Given I open the store
    Then the visible navigation links are:
      | Home     |
      | Contact  |
      | About us |
      | Cart     |
      | Log in   |
      | Sign up  |
    And the page title is "STORE"

  Scenario: The footer shows the shop's story and contact details
    Given I open the store
    Then the footer shows:
      | About Us                       |
      | Get in Touch                   |
      | Address: 2390 El Camino Real   |
      | Phone: +440 123456             |
      | Email: demo@blazemeter.com     |
      | Copyright © Product Store      |

  Scenario: The About us link opens the video modal
    Given I open the store
    When I open the About us modal
    Then the modal is titled "About us" and holds a video player

  Scenario: An empty cart still shows its column headings
    Given I open the store
    When I open the cart
    Then the cart table has the columns:
      | Pic   |
      | Title |
      | Price |
      | x     |
    And the cart is empty

  Scenario: The Home link leads from a product back to the catalog
    Given I open the store
    When I open the product "Sony vaio i5"
    And I follow the Home link
    Then I see 9 products on the page
    And the catalog contains "Samsung galaxy s6"
