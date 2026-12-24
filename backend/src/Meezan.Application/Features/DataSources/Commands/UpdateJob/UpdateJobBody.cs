namespace Meezan.Application.Features.DataSources.Commands.UpdateJob;

public sealed record UpdateJobBody(bool IsEnabled, string? Schedule = null);
