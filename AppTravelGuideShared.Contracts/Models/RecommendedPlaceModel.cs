namespace AppTravelGuideShared.Contracts.Models;

//სიის ერთი ჩანაწერი: ადგილის ერთი ლოკაცია. მრავალლოკაციიან ადგილს იმდენი ჩანაწერი აქვს, რამდენი ლოკაციაც
//(LocationNumber / LocationsCount). ვიზიტი ლოკაციაზე ფიქსირდება, ამიტომ LocationId-ით
public sealed class RecommendedPlaceModel
{
    public required int PlaceId { get; init; }
    public required int LocationId { get; init; }

    //ადგილის სახელი; უსახელოსთვის მისი მისამართი, ორივეს გარეშე „ადგილი {PlaceId}“
    public required string Caption { get; init; }

    public required int LocationNumber { get; init; }
    public required int LocationsCount { get; init; }
    public string? RegionName { get; init; }
    public string? MunicipalityName { get; init; }

    //ადგილის გვერდი georgiantravelguide.com-ზე; ხელით შეყვანილ ადგილს არ აქვს
    public string? SiteUrl { get; init; }

    public required double Latitude { get; init; }
    public required double Longitude { get; init; }

    //საწყისი წერტილიდან დათვლილი მარშრუტი; დაუთვლელისთვის null
    public int? RoadTimeMinutes { get; init; }
    public double? RoadDistanceKm { get; init; }

    public required int VisitsCount { get; init; }

    //Google Maps-ის მარშრუტი საწყისი წერტილიდან ამ ლოკაციამდე
    public required string DirectionsUrl { get; init; }
}
