# Lesson 7: BDD with Reqnroll (the successor of SpecFlow) and NUnit.
# Reqnroll turns each scenario into an NUnit test at build time, so dotnet test runs them.
@cart
Feature: Shopping cart
  As a shopper
  I want my cart to add up my order and apply coupons
  So that I pay the right amount

  Background:
    Given an empty cart

  @smoke
  Scenario: Adding the same product twice increases its quantity
    When I add 1 "Masala chai" at 8.00
    And I add 1 "Masala chai" at 8.00
    Then the cart holds 2 "Masala chai"
    And the subtotal is 16.00

  Scenario: Adding several products from a table
    When I add these products:
      | Product        | Price | Quantity |
      | Arabica coffee | 12.50 | 2        |
      | Dark cocoa     | 9.25  | 1        |
    Then the cart holds 3 items
    And the subtotal is 34.25

  Scenario: Removing a product
    Given I add 1 "Green tea" at 6.75
    When I remove "Green tea"
    Then the cart holds 0 items

  Rule: BEANS10 gives 10% off orders of 20 or more

    Scenario Outline: Applying a coupon
      Given I add 1 "Gift box" at <subtotal>
      When I apply the coupon "<code>"
      Then I see the message "<message>"
      And the total is <total>

      Examples:
        | subtotal | code    | message                                  | total |
        | 30.00    | BEANS10 | Coupon applied                           | 27.00 |
        | 20.00    | BEANS10 | Coupon applied                           | 18.00 |
        | 19.99    | BEANS10 | This coupon needs an order of 20 or more | 19.99 |
        | 30.00    | FREE50  | This coupon does not exist               | 30.00 |
