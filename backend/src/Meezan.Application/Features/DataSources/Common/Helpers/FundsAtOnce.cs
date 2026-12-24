namespace Meezan.Application.Features.DataSources.Common.Helpers;

public static class FundsAtOnce
{
    /// <summary>The caller waits while the source is asked with a pause for each fund, so a few at a time.</summary>
    public const int Most = 3;
}
