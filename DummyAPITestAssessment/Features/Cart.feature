Feature: Cart

A short summary of the feature
Background: 
Given Dummy API URL is valid and available

@tag1
Scenario: Verify user can add five products and validate the total discount percentage
    When I add five products to a cart "/carts/add"

