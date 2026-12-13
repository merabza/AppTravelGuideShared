using System;
using SystemTools.SharedKernel;
using Xunit;

namespace AppTravelGuideShared.Contracts.Tests.ErrorModels;

// The error type decides the HTTP status (NotFound 404, Problem 400), the code is what validators and the frontend
// match on, and the Georgian description is shown to the user as it is.
internal static class ErrorAssert
{
    public static void Check(Error error, string code, ErrorType type, params string[] mentioned)
    {
        Assert.Equal(code, error.Code);
        Assert.Equal(type, error.Type);
        Assert.False(string.IsNullOrWhiteSpace(error.Description));
        foreach (string fragment in mentioned)
        {
            Assert.Contains(fragment, error.Description, StringComparison.Ordinal);
        }
    }
}
