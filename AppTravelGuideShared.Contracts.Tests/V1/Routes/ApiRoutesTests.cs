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

    [Fact]
    public void GetStartPoints_IsStartPointsList()
    {
        Assert.Equal("api/v1/startpoints",
            ApiRoutes.ApiBase + ApiRoutes.StartPointsRoute.StartPointsBase + ApiRoutes.StartPointsRoute.GetStartPoints);
    }

    [Fact]
    public void GetRoadTimeIntervals_IsRoadTimeIntervalsList()
    {
        Assert.Equal("api/v1/roadtimeintervals",
            ApiRoutes.ApiBase + ApiRoutes.RoadTimeIntervalsRoute.RoadTimeIntervalsBase +
            ApiRoutes.RoadTimeIntervalsRoute.GetRoadTimeIntervals);
    }

    [Fact]
    public void GetRecommendedPlaces_IsRecommendedPlacesList()
    {
        Assert.Equal("api/v1/recommendedplaces",
            ApiRoutes.ApiBase + ApiRoutes.RecommendedPlacesRoute.RecommendedPlacesBase +
            ApiRoutes.RecommendedPlacesRoute.GetRecommendedPlaces);
    }

    [Fact]
    public void GetMotorcycles_IsMotorcyclesList()
    {
        Assert.Equal("api/v1/motorcycles",
            ApiRoutes.ApiBase + ApiRoutes.MotorcyclesRoute.MotorcyclesBase + ApiRoutes.MotorcyclesRoute.GetMotorcycles);
    }

    [Fact]
    public void GetLocationVisits_IsVisitsOfALocation()
    {
        Assert.Equal("api/v1/visits/bylocation/{locationId:int}",
            ApiRoutes.ApiBase + ApiRoutes.VisitsRoute.VisitsBase + ApiRoutes.VisitsRoute.GetLocationVisits);
    }

    [Fact]
    public void PostVisit_IsVisitsCollection()
    {
        Assert.Equal("api/v1/visits", ApiRoutes.ApiBase + ApiRoutes.VisitsRoute.VisitsBase + ApiRoutes.VisitsRoute.PostVisit);
    }

    [Fact]
    public void PostVisitImage_IsImagesOfAVisit()
    {
        Assert.Equal("api/v1/visits/{visitId:int}/images",
            ApiRoutes.ApiBase + ApiRoutes.VisitImagesRoute.VisitImagesBase + ApiRoutes.VisitImagesRoute.PostVisitImage);
    }

    [Fact]
    public void GetVisitImage_IsOneImageOfAVisit()
    {
        Assert.Equal("api/v1/visits/{visitId:int}/images/{visitImageId:int}",
            ApiRoutes.ApiBase + ApiRoutes.VisitImagesRoute.VisitImagesBase + ApiRoutes.VisitImagesRoute.GetVisitImage);
    }
}
