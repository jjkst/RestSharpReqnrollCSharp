using System.Text.Json;
using Reqnroll;
using RestSharp;
using RestSharpReqnrollApi.IntegrationTests.Models;
using RestSharpReqnrollApi.IntegrationTests.Support;
using Shouldly;

namespace RestSharpReqnrollApi.IntegrationTests.StepDefinitions;

[Binding]
public sealed class PostsStepDefinitions
{
    private readonly ApiClient _apiClient;

    public PostsStepDefinitions(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [Then("the response should contain {int} posts")]
    public void ThenTheResponseShouldContainNPosts(int count)
    {
        var posts = JsonSerializer.Deserialize<List<Post>>(_apiClient.LastResponse!.Content!);
        posts.ShouldNotBeNull();
        posts.Count.ShouldBe(count);
    }

    [Then("the response should contain post with title {string}")]
    public void ThenTheResponseShouldContainPostWithTitle(string title)
    {
        var post = JsonSerializer.Deserialize<Post>(_apiClient.LastResponse!.Content!);
        post!.Title.ShouldBe(title);
    }

    [Then("the response should contain {int} comments")]
    public void ThenTheResponseShouldContainNComments(int count)
    {
        var comments = JsonSerializer.Deserialize<List<Comment>>(_apiClient.LastResponse!.Content!);
        comments.ShouldNotBeNull();
        comments.Count.ShouldBe(count);
    }

    [When("I create a post with title {string} body {string} and userId {int}")]
    public async Task WhenICreateAPostWithTitleBodyAndUserId(string title, string body, int userId)
    {
        var postBody = new CreatePostRequest { Title = title, Body = body, UserId = userId };
        var request = new RestRequest("/posts").AddJsonBody(postBody);
        _apiClient.LastResponse = await _apiClient.Client.ExecutePostAsync(request);
    }

    [Then("the response should contain the created post title {string}")]
    public void ThenTheResponseShouldContainTheCreatedPostTitle(string title)
    {
        var post = JsonSerializer.Deserialize<Post>(_apiClient.LastResponse!.Content!);
        post!.Title.ShouldBe(title);
        post.Id.ShouldBeGreaterThan(0);
    }

    [When("I update post {int} with title {string} body {string} and userId {int}")]
    public async Task WhenIUpdatePostWithTitleBodyAndUserId(int postId, string title, string body, int userId)
    {
        var postBody = new CreatePostRequest { Title = title, Body = body, UserId = userId };
        var request = new RestRequest($"/posts/{postId}").AddJsonBody(postBody);
        _apiClient.LastResponse = await _apiClient.Client.ExecutePutAsync(request);
    }

    [Then("the response should contain the updated post title {string}")]
    public void ThenTheResponseShouldContainTheUpdatedPostTitle(string title)
    {
        var post = JsonSerializer.Deserialize<Post>(_apiClient.LastResponse!.Content!);
        post!.Title.ShouldBe(title);
    }

    [Then("all posts should belong to userId {int}")]
    public void ThenAllPostsShouldBelongToUserId(int userId)
    {
        var posts = JsonSerializer.Deserialize<List<Post>>(_apiClient.LastResponse!.Content!);
        posts.ShouldNotBeNull();
        posts.ShouldNotBeEmpty();
        posts.ShouldAllBe(p => p.UserId == userId);
    }
}
