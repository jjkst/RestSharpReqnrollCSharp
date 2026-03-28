using RestSharp;

namespace RestSharpReqnrollApi.IntegrationTests.Support;

public class ApiClient
{
    public RestClient Client { get; }
    public RestResponse? LastResponse { get; set; }

    public ApiClient()
    {
        var baseUrl = EnvironmentConfig.BaseUrl;
        Client = new RestClient(baseUrl);
    }
}
