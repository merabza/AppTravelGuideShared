namespace AppTravelGuideShared.Contracts.Models;

//საწყისი წერტილი, საიდანაც მარშრუტები ითვლება (მხოლოდ მდებარეობიანი FromPoints)
public sealed class StartPointModel
{
    public required int FromPointId { get; init; }
    public required string Name { get; init; }
}
