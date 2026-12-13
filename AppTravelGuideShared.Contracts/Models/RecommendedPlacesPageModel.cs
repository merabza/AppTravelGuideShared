using System.Collections.Generic;

namespace AppTravelGuideShared.Contracts.Models;

//სიის ერთი პორცია; HasMore — მომდევნო პორციაც არის
public sealed class RecommendedPlacesPageModel
{
    public required List<RecommendedPlaceModel> Items { get; init; }
    public required bool HasMore { get; init; }
}
