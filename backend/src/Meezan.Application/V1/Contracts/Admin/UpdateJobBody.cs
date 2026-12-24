namespace Meezan.Application.V1.Contracts.Admin;

public sealed record UpdateJobBody(bool IsEnabled, string? Schedule = null);
