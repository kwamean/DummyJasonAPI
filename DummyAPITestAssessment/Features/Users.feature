Feature: Users

A short summary of the feature

@api_regression
Scenario: Verify and validate how many users have red hair
	Given Dummy API URL is valid and available
	When I send a GET request to "/users?limit=0" 
	Then the response status code should be 200
	And the response should contain total number of users with "Red" hair