Feature: Cart

A short summary of the feature

Background: 
Given Dummy API URL is valid and available

@api_regression
Scenario: Verify user can add five products and validate the total discount percentage
    When I add the products from "NewProducts.json" using "/products/add"
    Then the response status code should be 201
    #And 5 products should have been added
    And the total discount percentage should match the payload file "ProductPayloads.json"


@api_regression  
Scenario: Verify user can delete cart
    When I send a DELETE request to "/carts/1"
    Then the response status code should be 200
