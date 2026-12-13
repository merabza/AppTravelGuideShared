namespace AppTravelGuideShared.Contracts.Models;

//მოტოციკლი ვიზიტის ფორმის ამრჩევისთვის; Description — მწარმოებელი, მოდელი, წელი და ნომერი, რაც შევსებულია
public sealed class MotorcycleListItemModel
{
    public required int MotorcycleId { get; init; }
    public required string MotorcycleKey { get; init; }
    public string? Description { get; init; }
}
