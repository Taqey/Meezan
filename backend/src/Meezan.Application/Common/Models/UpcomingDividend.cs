namespace Meezan.Application.Common.Models;

/// <param name="FirstSeenOn">The day we learned of it.</param>
public sealed record UpcomingDividend(string Ticker, DateOnly Day, decimal Amount, DateOnly? PaidOn, DateOnly FirstSeenOn);
