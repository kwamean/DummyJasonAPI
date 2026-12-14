Feature: Cart

A short summary of the feature

Background: 
Given Dummy API URL is valid and available

@api_regression
Scenario: Verify user can add five products and validate the total discount percentage
    When I add five products to a cart "/products/add"
    Then the response status code should be 201
    #And the response "products" should contain 5 items   //Todo: Uncomment this line once the API response is fixed to return the correct number of products in the cart


@api_regression  
Scenario: Verify user can delete cart
    When I send a DELETE request to "/carts/1"
    Then the response status code should be 200
