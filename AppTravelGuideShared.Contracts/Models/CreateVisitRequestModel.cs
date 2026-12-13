using System;

namespace AppTravelGuideShared.Contracts.Models;

//ახალი ვიზიტი: რომელი ლოკაცია, რომელი მოტოციკლით, რა თარიღში; კომენტარი არასავალდებულოა.
//სურათები ვიზიტის შექმნის შემდეგ სათითაოდ იტვირთება
public sealed class CreateVisitRequestModel
{
    public required int LocationId { get; init; }
    public required int MotorcycleId { get; init; }
    public required DateTime VisitDate { get; init; }
    public string? Comment { get; init; }
}
