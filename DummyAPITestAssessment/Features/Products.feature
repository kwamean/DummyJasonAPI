Feature: Products

A short summary of the feature
Background: 
Given Dummy API URL is valid and available

@api_regression

Scenario: Verify and validate the price of iPhone 13 Pro
    When I send a GET request to product endpoint "/products/search?q=iPhone 13 Pro"
    Then the response status code should be 200
    And the response should contain a product titled "iPhone 13 Pro"
    And the price of "iPhone 13 Pro" should be 1099.9

Scenario: Verify user can retrieve the 15th product using pagination
  When I send a GET request to product endpoint "products?limit=1&skip=14&select=id,title,price"
  Then I should receive a 200 OK response
  And the response array "products" should contain 1 items
  And the response should have skip 14 and limit 1
  And the product at position 1 should have id 15, title "<expected title>" and price <expected price>

 Scenario: Update the title of product 121
  When I send a PUT request to "products/121" with title "Updated Product Title"
  Then I should receive a 200 OK response
  And the response should have id 121 and title "Updated Product Title"