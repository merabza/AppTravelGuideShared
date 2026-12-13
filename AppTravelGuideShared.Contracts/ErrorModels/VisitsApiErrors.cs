using SystemTools.SharedKernel;

namespace AppTravelGuideShared.Contracts.ErrorModels;

//ვიზიტებისა და მათი სურათების API-ის შეცდომები
public static class VisitsApiErrors
{
    public static Error LocationNotFound(int locationId)
    {
        return Error.NotFound(nameof(LocationNotFound), $"ლოკაცია იდენტიფიკატორით {locationId} ვერ მოიძებნა");
    }

    public static Error MotorcycleNotFound(int motorcycleId)
    {
        return Error.NotFound(nameof(MotorcycleNotFound), $"მოტოციკლი იდენტიფიკატორით {motorcycleId} ვერ მოიძებნა");
    }

    public static Error VisitNotFound(int visitId)
    {
        return Error.NotFound(nameof(VisitNotFound), $"ვიზიტი იდენტიფიკატორით {visitId} ვერ მოიძებნა");
    }

    public static Error VisitImageNotFound(int visitId, int visitImageId)
    {
        return Error.NotFound(nameof(VisitImageNotFound),
            $"ვიზიტს {visitId} სურათი იდენტიფიკატორით {visitImageId} არ აქვს");
    }

    public static Error VisitImageFileNotFound(string fileName)
    {
        return Error.NotFound(nameof(VisitImageFileNotFound), $"სურათის ფაილი {fileName} სურათების საქაღალდეში არ არის");
    }

    public static Error LocationIdMustBePositive()
    {
        return Error.Problem(nameof(LocationIdMustBePositive), "ლოკაცია არჩეული უნდა იყოს");
    }

    public static Error MotorcycleIdMustBePositive()
    {
        return Error.Problem(nameof(MotorcycleIdMustBePositive), "მოტოციკლი არჩეული უნდა იყოს");
    }

    public static Error VisitDateRequired()
    {
        return Error.Problem(nameof(VisitDateRequired), "ვიზიტის თარიღი შევსებული უნდა იყოს");
    }

    public static Error VisitDateInFuture()
    {
        return Error.Problem(nameof(VisitDateInFuture), "ვიზიტის თარიღი მომავალში არ შეიძლება იყოს");
    }

    public static Error CommentTooLong(int maxLength)
    {
        return Error.Problem(nameof(CommentTooLong), $"კომენტარის სიგრძე არ უნდა აღემატებოდეს {maxLength} სიმბოლოს");
    }

    public static Error ImageFileRequired()
    {
        return Error.Problem(nameof(ImageFileRequired), "სურათის ფაილი არჩეული უნდა იყოს");
    }

    public static Error ImageFileTooLarge(int maxMegabytes)
    {
        return Error.Problem(nameof(ImageFileTooLarge), $"სურათის ფაილი {maxMegabytes} MB-ზე დიდი არ შეიძლება იყოს");
    }

    public static Error ImageTypeNotSupported()
    {
        return Error.Problem(nameof(ImageTypeNotSupported), "სურათი JPEG, PNG ან WebP ფორმატის უნდა იყოს");
    }
}
