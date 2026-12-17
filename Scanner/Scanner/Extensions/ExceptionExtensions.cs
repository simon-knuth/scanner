using System;

namespace Scanner.Extensions;

public static class ExceptionExtensions
{
    // Win32 errors (as HResults) for a file that another process has open in a way that conflicts with the operation
    private const int HResultSharingViolation = unchecked((int)0x80070020);  // ERROR_SHARING_VIOLATION
    private const int HResultLockViolation = unchecked((int)0x80070021);     // ERROR_LOCK_VIOLATION
    private const int HResultUserMappedFile = unchecked((int)0x800704C8);    // ERROR_USER_MAPPED_FILE

    /// <summary>
    ///     Gets whether the exception (or one of its inner exceptions) reports that another process has the file open, e.g. a
    ///     viewer that doesn't share it with writers.
    /// </summary>
    public static bool IsFileInUse(this Exception exception)
    {
        for (Exception? current = exception; current != null; current = current.InnerException)
        {
            if (current.HResult is HResultSharingViolation or HResultLockViolation or HResultUserMappedFile)
                return true;
        }

        return false;
    }

    /// <summary>
    ///     Gets the restricted description that WinRT attached to the exception (or one of its inner exceptions), if any.
    ///     It is set by the failing component (e.g. the scanner driver) and may tell the user how to resolve the error.
    /// </summary>
    public static string? GetRestrictedDescription(this Exception exception)
    {
        for (Exception? current = exception; current != null; current = current.InnerException)
        {
            if (current.Data["RestrictedDescription"] is string restrictedDescription && !string.IsNullOrWhiteSpace(restrictedDescription))
                return restrictedDescription.Trim();
        }

        return null;
    }
}
