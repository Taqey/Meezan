namespace Meezan.Application.Common.Services.Shariah;

/// <summary>Which path produced the overall verdict (stored on VerdictSource).</summary>
public static class OverallSource
{
    public const string Activity = "Activity";
    public const string Boards = "Boards";
    public const string Halal = "Halal";
    public const string HalalScholars = "HalalScholars";
    public const string EGX33 = "EGX33";
    public const string BoardsFallback = "BoardsFallback";
    public const string HalalNonCompliant = "HalalNonCompliant";
    public const string GapFill = "GapFill";
    public const string Insufficient = "Insufficient";
    public const string Stored = "Stored";
    public const string Unknown = "Unknown";
}
