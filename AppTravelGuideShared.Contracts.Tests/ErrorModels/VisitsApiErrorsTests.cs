using AppTravelGuideShared.Contracts.ErrorModels;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuideShared.Contracts.Tests.ErrorModels;

public sealed class VisitsApiErrorsTests
{
    [Fact]
    public void LocationNotFound_IsNotFoundAndNamesTheId()
    {
        ErrorAssert.Check(VisitsApiErrors.LocationNotFound(5), nameof(VisitsApiErrors.LocationNotFound), ErrorType.NotFound,
            "5");
    }

    [Fact]
    public void MotorcycleNotFound_IsNotFoundAndNamesTheId()
    {
        ErrorAssert.Check(VisitsApiErrors.MotorcycleNotFound(6), nameof(VisitsApiErrors.MotorcycleNotFound),
            ErrorType.NotFound, "6");
    }

    [Fact]
    public void VisitNotFound_IsNotFoundAndNamesTheId()
    {
        ErrorAssert.Check(VisitsApiErrors.VisitNotFound(7), nameof(VisitsApiErrors.VisitNotFound), ErrorType.NotFound, "7");
    }

    [Fact]
    public void VisitImageNotFound_IsNotFoundAndNamesBothIds()
    {
        ErrorAssert.Check(VisitsApiErrors.VisitImageNotFound(7, 21), nameof(VisitsApiErrors.VisitImageNotFound),
            ErrorType.NotFound, "7", "21");
    }

    [Fact]
    public void VisitImageFileNotFound_IsNotFoundAndNamesTheFile()
    {
        ErrorAssert.Check(VisitsApiErrors.VisitImageFileNotFound("visit7_1.jpg"),
            nameof(VisitsApiErrors.VisitImageFileNotFound), ErrorType.NotFound, "visit7_1.jpg");
    }

    [Fact]
    public void LocationIdMustBePositive_IsProblem()
    {
        ErrorAssert.Check(VisitsApiErrors.LocationIdMustBePositive(), nameof(VisitsApiErrors.LocationIdMustBePositive),
            ErrorType.Problem);
    }

    [Fact]
    public void MotorcycleIdMustBePositive_IsProblem()
    {
        ErrorAssert.Check(VisitsApiErrors.MotorcycleIdMustBePositive(),
            nameof(VisitsApiErrors.MotorcycleIdMustBePositive), ErrorType.Problem);
    }

    [Fact]
    public void VisitDateRequired_IsProblem()
    {
        ErrorAssert.Check(VisitsApiErrors.VisitDateRequired(), nameof(VisitsApiErrors.VisitDateRequired), ErrorType.Problem);
    }

    [Fact]
    public void VisitDateInFuture_IsProblem()
    {
        ErrorAssert.Check(VisitsApiErrors.VisitDateInFuture(), nameof(VisitsApiErrors.VisitDateInFuture), ErrorType.Problem);
    }

    [Fact]
    public void CommentTooLong_IsProblemAndNamesTheMaximum()
    {
        ErrorAssert.Check(VisitsApiErrors.CommentTooLong(1000), nameof(VisitsApiErrors.CommentTooLong), ErrorType.Problem,
            "1000");
    }

    [Fact]
    public void ImageFileRequired_IsProblem()
    {
        ErrorAssert.Check(VisitsApiErrors.ImageFileRequired(), nameof(VisitsApiErrors.ImageFileRequired), ErrorType.Problem);
    }

    [Fact]
    public void ImageFileTooLarge_IsProblemAndNamesTheMaximum()
    {
        ErrorAssert.Check(VisitsApiErrors.ImageFileTooLarge(10), nameof(VisitsApiErrors.ImageFileTooLarge),
            ErrorType.Problem, "10");
    }

    [Fact]
    public void ImageTypeNotSupported_IsProblem()
    {
        ErrorAssert.Check(VisitsApiErrors.ImageTypeNotSupported(), nameof(VisitsApiErrors.ImageTypeNotSupported),
            ErrorType.Problem);
    }
}
