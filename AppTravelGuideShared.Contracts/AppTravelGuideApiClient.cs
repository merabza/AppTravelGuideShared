using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using BackendCarcassShared.Contracts.V1.Requests;
using BackendCarcassShared.Contracts.V1.Responses;
using BackendCarcassShared.Contracts.V1.Routes;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using SystemTools.ApiContracts;
using SystemTools.ReCounterContracts;
using SystemTools.SharedKernel;

namespace AppTravelGuideShared.Contracts;

//TravelGuide-ის ვებ-აპის API-ის კლიენტი; server არის API-ის ბაზური მისამართი api/v1-ის ჩათვლით
public sealed class AppTravelGuideApiClient : ApiClient
{
    public AppTravelGuideApiClient(ILogger logger, IHttpClientFactory httpClientFactory, string server,
        bool useConsole) : base(logger, httpClientFactory, server, null, null, useConsole)
    {
    }

    public Task<Result> IsCurrentUserValid(CancellationToken cancellationToken = default)
    {
        return GetAsync(CarcassApiRoutes.UserRights.UserRightsBase + CarcassApiRoutes.UserRights.IsCurrentUserValid,
            cancellationToken);
    }

    public Task<Result<LoginResponse>> Login(LoginRequest loginRequest, CancellationToken cancellationToken = default)
    {
        return PostAsyncReturn<LoginResponse>(
            CarcassApiRoutes.Authentication.AuthenticationBase + CarcassApiRoutes.Authentication.Login, false,
            JsonConvert.SerializeObject(loginRequest), cancellationToken);
    }

    public void SetToken(string loginResponseToken)
    {
        AccessToken = loginResponseToken;
        (MessageHubClient as ReCounterMessageHubClient)?.SetToken(AccessToken);
    }
}
