using AppTravelGuideShared.Contracts.ErrorModels;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuideShared.Contracts.Tests.ErrorModels;

public sealed class RecommendedPlacesApiErrorsTests
{
    [Fact]
    public void StartPointNotFound_IsNotFoundAndNamesTheId()
    {
        ErrorAssert.Check(RecommendedPlacesApiErrors.StartPointNotFound(17),
            nameof(RecommendedPlacesApiErrors.StartPointNotFound), ErrorType.NotFound, "17");
    }

    [Fact]
    public void MinRoadTimeMustNotBeNegative_IsProblem()
    {
        ErrorAssert.Check(RecommendedPlacesApiErrors.MinRoadTimeMustNotBeNegative(),
            nameof(RecommendedPlacesApiErrors.MinRoadTimeMustNotBeNegative), ErrorType.Problem);
    }

    [Fact]
    public void MaxVisitsCountMustNotBeNegative_IsProblem()
    {
        ErrorAssert.Check(RecommendedPlacesApiErrors.MaxVisitsCountMustNotBeNegative(),
            nameof(RecommendedPlacesApiErrors.MaxVisitsCountMustNotBeNegative), ErrorType.Problem);
    }

    [Fact]
    public void SkipMustNotBeNegative_IsProblem()
    {
        ErrorAssert.Check(RecommendedPlacesApiErrors.SkipMustNotBeNegative(),
            nameof(RecommendedPlacesApiErrors.SkipMustNotBeNegative), ErrorType.Problem);
    }

    [Fact]
    public void TakeOutOfRange_IsProblemAndNamesTheMaximum()
    {
        ErrorAssert.Check(RecommendedPlacesApiErrors.TakeOutOfRange(50), nameof(RecommendedPlacesApiErrors.TakeOutOfRange),
            ErrorType.Problem, "50");
    }
}
