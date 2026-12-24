namespace Meezan.Application.Features.DataSources.Common.Models;

/// <summary>The fund of ours that is closest to one of the source.</summary>
/// <param name="IsSame">Probably the same one. When false, <paramref name="Reason"/> says what tells them apart.</param>
/// <param name="Closeness">0 to 1, how much of the names agrees.</param>
public sealed record FundMatch(string Code, bool IsSame, string Reason, double Closeness);
