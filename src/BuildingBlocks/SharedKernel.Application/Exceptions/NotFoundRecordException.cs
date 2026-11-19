using System.Diagnostics.CodeAnalysis;

namespace SharedKernel.Application.Exceptions;

public class NotFoundRecordException : Exception
{
    public NotFoundRecordException(string? message = null, Exception? innerException = null)
        : base(message, innerException)
    {
        if (string.IsNullOrEmpty(message))
            message = "رکورد مورد نظر یافت نشد.";
    }

    public static void ThrowIfNull([NotNull] object? obj, string? message, Exception? innerException = null)
    {
        if (obj is null)
            throw new NotFoundRecordException(message, innerException);
    }
}
