namespace AppTravelGuideShared.Contracts.Models;

//გზის დროის ინტერვალი წუთებში: MinDistanceTimes-ის ერთი მნიშვნელობიდან მომდევნომდე; ბოლოს ზედა ზღვარი არ აქვს
public sealed class RoadTimeIntervalModel
{
    public required int MinRoadTimeMinutes { get; init; }
    public int? MaxRoadTimeMinutes { get; init; }
}
