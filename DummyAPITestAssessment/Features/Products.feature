Feature: Products

A short summary of the feature
Background: 
Given Dummy API URL is valid and available

@api_regression

Scenario: Verify and validate the price of iPhone 13 Pro
    When I send a GET request to "/products/search?q=iPhone 13 Pro"
    Then the response status code should be 200
    And the response should contain a product titled "iPhone 13 Pro"
    And the price of "iPhone 13 Pro" should be 1099.99
    And the price of "iPhone 13 Pro" should be greater than 0
