using System;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BackendCarcassShared.Contracts.V1.Requests;
using BackendCarcassShared.Contracts.V1.Responses;
using Microsoft.Extensions.Logging;
using Moq;
using Moq.Protected;
using Newtonsoft.Json;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuideShared.Contracts.Tests;

[SuppressMessage("Reliability", "CA2000:Dispose objects before losing scope",
    Justification = "HttpResponseMessage instances are disposed by the HttpClient mock framework")]
public sealed class AppTravelGuideApiClientTests : IDisposable
{
    private const string TestServer = "https://test-server.com/api/v1";
    private const bool UseConsole = false;
    private readonly HttpClient _httpClient;
    private readonly Mock<IHttpClientFactory> _mockHttpClientFactory;
    private readonly Mock<HttpMessageHandler> _mockHttpMessageHandler;
    private readonly Mock<ILogger> _mockLogger;

    public AppTravelGuideApiClientTests()
    {
        _mockLogger = new Mock<ILogger>();
        _mockHttpClientFactory = new Mock<IHttpClientFactory>();
        _mockHttpMessageHandler = new Mock<HttpMessageHandler>();

        _httpClient = new HttpClient(_mockHttpMessageHandler.Object) { BaseAddress = new Uri(TestServer) };

        _mockHttpClientFactory.Setup(f => f.CreateClient(It.IsAny<string>())).Returns(_httpClient);
    }

    public void Dispose()
    {
        _httpClient.Dispose();
    }

    [Fact]
    public async Task IsCurrentUserValid_CallsTheUserRightsEndpointWithGet()
    {
        Respond(HttpStatusCode.OK, "[]");

        Result result = await CreateClient().IsCurrentUserValid();

        Assert.True(result.IsSuccess);
        VerifySent(HttpMethod.Get, "/api/v1/userrights/iscurrentuservalid");
    }

    [Fact]
    public async Task IsCurrentUserValid_WhenTheServerAnswers401_ReturnsAFailure()
    {
        Respond(HttpStatusCode.Unauthorized, string.Empty);

        Result result = await CreateClient().IsCurrentUserValid();

        Assert.True(result.IsFailure);
    }

    [Fact]
    public async Task Login_PostsTheSerializedRequest_AndReturnsTheResponse()
    {
        var loginRequest = new LoginRequest { UserName = "testuser", Password = "testpassword" };
        string? capturedContent = null;
        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(JsonConvert.SerializeObject(new LoginResponse
                {
                    Token = "test-token", UserName = "testuser"
                }))
            }).Callback<HttpRequestMessage, CancellationToken>((req, ct) =>
            {
                capturedContent = req.Content?.ReadAsStringAsync(ct).GetAwaiter().GetResult();
            });

        Result<LoginResponse> result = await CreateClient().Login(loginRequest);

        Assert.True(result.IsSuccess);
        Assert.Equal("test-token", result.Value.Token);
        Assert.NotNull(capturedContent);
        Assert.Contains("testuser", capturedContent, StringComparison.Ordinal);
        VerifySent(HttpMethod.Post, "/api/v1/authentication/login");
    }

    [Fact]
    public async Task IsCurrentUserValid_SendsTheTokenSetBefore()
    {
        Respond(HttpStatusCode.OK, "[]");
        AppTravelGuideApiClient client = CreateClient();

        client.SetToken("the-token");
        _ = await client.IsCurrentUserValid();

        _mockHttpMessageHandler.Protected().Verify("SendAsync", Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Headers.Authorization != null && req.Headers.Authorization.Parameter == "the-token"),
            ItExpr.IsAny<CancellationToken>());
    }

    private AppTravelGuideApiClient CreateClient()
    {
        return new AppTravelGuideApiClient(_mockLogger.Object, _mockHttpClientFactory.Object, TestServer, UseConsole);
    }

    private void Respond(HttpStatusCode statusCode, string content)
    {
        _mockHttpMessageHandler.Protected()
            .Setup<Task<HttpResponseMessage>>("SendAsync", ItExpr.IsAny<HttpRequestMessage>(),
                ItExpr.IsAny<CancellationToken>())
            .ReturnsAsync(() => new HttpResponseMessage(statusCode) { Content = new StringContent(content) });
    }

    private void VerifySent(HttpMethod method, string uriPart)
    {
        _mockHttpMessageHandler.Protected().Verify("SendAsync", Times.Once(),
            ItExpr.Is<HttpRequestMessage>(req =>
                req.Method == method &&
                req.RequestUri!.ToString().Contains(uriPart, StringComparison.OrdinalIgnoreCase)),
            ItExpr.IsAny<CancellationToken>());
    }
}
