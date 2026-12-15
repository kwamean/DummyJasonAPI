Feature: Users

A short summary of the feature

Background: 
Given Dummy API URL is valid and available

@api_regression
Scenario: Verify and validate how many users have red hair
	When I send a GET request to "/users?limit=0" 
	Then the response status code should be 200
	And the response should contain total number of users with "Red" hair Colour

@api_regression
Scenario: Add a user with profile and complete address details
    When I send a new user POST "NewUserPayload.json" to "/users/add"
	Then the response status code should be 201