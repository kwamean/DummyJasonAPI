Feature: Authentication

A short summary of the feature

@api_regression
Scenario: Verify that the user is authenticated and the access token is stored
	Given Dummy API URL is valid and available
	When I send a POST request to "/auth/login" with valid credentials
	Then I should receive a 200 OK response

@api_regression
Scenario: Verify the Id, first name and last name of the current authenticated user
	Given Dummy API URL is valid and available
	When I send a POST request to "/auth/login" with valid credentials
	And I store the access token from the login response
	When I send a GET request to "/auth/me" with the access token
	Then the response status code should be 200
	And the user id should match the expected id
	And the user first name should match the expected first name
	And the user last name should match the expected last name
