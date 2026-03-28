Feature: Posts API

As an API consumer
I want to manage posts via the REST API
So that I can create, read, update, and delete posts

Scenario: Get all posts
	Given the API is available
	When I send a GET request to "/posts"
	Then the response status code should be 200
	And the response should contain 100 posts

Scenario: Get a single post
	Given the API is available
	When I send a GET request to "/posts/1"
	Then the response status code should be 200
	And the response should contain post with title "sunt aut facere repellat provident occaecati excepturi optio reprehenderit"

Scenario: Get comments for a post
	Given the API is available
	When I send a GET request to "/posts/1/comments"
	Then the response status code should be 200
	And the response should contain 5 comments

Scenario: Create a new post
	Given the API is available
	When I create a post with title "Test Post" body "This is a test" and userId 1
	Then the response status code should be 201
	And the response should contain the created post title "Test Post"

Scenario: Update a post
	Given the API is available
	When I update post 1 with title "Updated Title" body "Updated body" and userId 1
	Then the response status code should be 200
	And the response should contain the updated post title "Updated Title"

Scenario: Delete a post
	Given the API is available
	When I send a DELETE request to "/posts/1"
	Then the response status code should be 200

Scenario: Filter posts by userId
	Given the API is available
	When I send a GET request to "/posts?userId=1"
	Then the response status code should be 200
	And all posts should belong to userId 1
