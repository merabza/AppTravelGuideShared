using System;
using System.Collections.Generic;

namespace AppTravelGuideShared.Contracts.Models;

//ლოკაციის ერთი ვიზიტი სურათებით
public sealed class LocationVisitModel
{
    public required int VisitId { get; init; }
    public required DateTime VisitDate { get; init; }
    public required string MotorcycleKey { get; init; }
    public string? Comment { get; init; }
    public required List<VisitImageModel> Images { get; init; }
}
