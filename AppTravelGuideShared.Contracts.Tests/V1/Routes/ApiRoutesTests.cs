using AppTravelGuideShared.Contracts.V1.Routes;
using Xunit;

namespace AppTravelGuideShared.Contracts.Tests.V1.Routes;

// The backend maps ApiBase + group base + route, the client calls group base + route on a server address that ends
// with api/v1; both must give the same path.
public sealed class ApiRoutesTests
{
    [Fact]
    public void ApiBase_IsApiV1()
    {
        Assert.Equal("api/v1", ApiRoutes.ApiBase);
    }
}
