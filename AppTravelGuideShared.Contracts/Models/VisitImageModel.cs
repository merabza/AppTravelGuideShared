namespace AppTravelGuideShared.Contracts.Models;

//ვიზიტის სურათი: ფაილი GET api/v1/visits/{visitId}/images/{VisitImageId}-ით მოდის
public sealed class VisitImageModel
{
    public required int VisitImageId { get; init; }
    public required string FileName { get; init; }
}
