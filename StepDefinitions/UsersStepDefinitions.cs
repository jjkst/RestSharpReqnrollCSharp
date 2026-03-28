using System.Text.Json;
using Reqnroll;
using RestSharp;
using RestSharpReqnrollApi.IntegrationTests.Models;
using RestSharpReqnrollApi.IntegrationTests.Support;
using Shouldly;

namespace RestSharpReqnrollApi.IntegrationTests.StepDefinitions;

[Binding]
public sealed class UsersStepDefinitions
{
    private readonly ApiClient _apiClient;

    public UsersStepDefinitions(ApiClient apiClient)
    {
        _apiClient = apiClient;
    }

    [Given("the API is available")]
    public void GivenTheApiIsAvailable()
    {
        _apiClient.Client.ShouldNotBeNull();
    }

    [When("I send a GET request to {string}")]
    public async Task WhenISendAGetRequestTo(string endpoint)
    {
        var request = new RestRequest(endpoint);
        _apiClient.LastResponse = await _apiClient.Client.ExecuteAsync(request);
    }

    [When("I send a DELETE request to {string}")]
    public async Task WhenISendADeleteRequestTo(string endpoint)
    {
        var request = new RestRequest(endpoint);
        _apiClient.LastResponse = await _apiClient.Client.ExecuteAsync(request, Method.Delete);
    }

    [Then("the response status code should be {int}")]
    public void ThenTheResponseStatusCodeShouldBe(int statusCode)
    {
        ((int)_apiClient.LastResponse!.StatusCode).ShouldBe(statusCode);
    }

    [Then("the response should contain user with name {string}")]
    public void ThenTheResponseShouldContainUserWithName(string name)
    {
        var user = JsonSerializer.Deserialize<User>(_apiClient.LastResponse!.Content!);
        user!.Name.ShouldBe(name);
    }

    [Then("the response should contain {int} users")]
    public void ThenTheResponseShouldContainNUsers(int count)
    {
        var users = JsonSerializer.Deserialize<List<User>>(_apiClient.LastResponse!.Content!);
        users.ShouldNotBeNull();
        users.Count.ShouldBe(count);
    }
}
