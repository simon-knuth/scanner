using System;

namespace Scanner.Models;

/// <summary>
/// Thrown when the scanner can't take the selected <see cref="ScanArea"/>, e.g. a paper size its feeder
/// doesn't support. The user can fix it by choosing another scan area.
/// </summary>
public class ScanAreaNotSupportedException : ArgumentException
{
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    // CONSTRUCTORS / FACTORIES /////////////////////////////////////////////////////////////////////////////////////////////
    /////////////////////////////////////////////////////////////////////////////////////////////////////////////////////////
    public ScanAreaNotSupportedException(string message) : base(message) { }
    public ScanAreaNotSupportedException(string message, Exception inner) : base(message, inner) { }
}
