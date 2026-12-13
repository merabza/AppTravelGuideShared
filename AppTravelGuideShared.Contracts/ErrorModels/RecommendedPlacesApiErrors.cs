using SystemTools.SharedKernel;

namespace AppTravelGuideShared.Contracts.ErrorModels;

//მარშრუტების სიის (საწყისი წერტილი, ინტერვალი, რეკომენდებული ადგილები) API-ის შეცდომები
public static class RecommendedPlacesApiErrors
{
    public static Error StartPointNotFound(int fromPointId)
    {
        return Error.NotFound(nameof(StartPointNotFound),
            $"საწყისი წერტილი იდენტიფიკატორით {fromPointId} ვერ მოიძებნა ან მდებარეობა არ აქვს");
    }

    public static Error MinRoadTimeMustNotBeNegative()
    {
        return Error.Problem(nameof(MinRoadTimeMustNotBeNegative), "გზის მინიმალური დრო უარყოფითი არ შეიძლება იყოს");
    }

    public static Error MaxVisitsCountMustNotBeNegative()
    {
        return Error.Problem(nameof(MaxVisitsCountMustNotBeNegative),
            "ვიზიტების მაქსიმალური რაოდენობა უარყოფითი არ შეიძლება იყოს");
    }

    public static Error SkipMustNotBeNegative()
    {
        return Error.Problem(nameof(SkipMustNotBeNegative), "გამოსატოვებელი ჩანაწერების რაოდენობა უარყოფითი არ შეიძლება იყოს");
    }

    public static Error TakeOutOfRange(int maxTake)
    {
        return Error.Problem(nameof(TakeOutOfRange), $"ერთ პორციაში 1-დან {maxTake}-მდე ჩანაწერი შეიძლება მოითხოვო");
    }
}
