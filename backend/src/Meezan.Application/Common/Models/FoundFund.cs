namespace Meezan.Application.Common.Models;

/// <summary>One fund of the source, as the check for new funds remembers it.</summary>
/// <param name="Key">The source's own number, so a changed code is still recognised.</param>
/// <param name="Page">The last part of its address.</param>
/// <param name="OurCode">The fund of ours it is, or probably is.</param>
public sealed record FoundFund(string Key, string Code, string Name, FoundFundState State, string? OurCode, string Page);
