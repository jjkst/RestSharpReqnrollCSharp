Feature: Users API

As an API consumer
I want to manage users via the REST API
So that I can perform CRUD operations

Scenario: Get a single user
	Given the API is available
	When I send a GET request to "/users/1"
	Then the response status code should be 200
	And the response should contain user with name "Leanne Graham"

Scenario: Get list of users
	Given the API is available
	When I send a GET request to "/users"
	Then the response status code should be 200
	And the response should contain 10 users

Scenario: Get a non-existent user
	Given the API is available
	When I send a GET request to "/users/999"
	Then the response status code should be 404
