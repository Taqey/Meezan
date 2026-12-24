namespace Meezan.Application.Features.Settings.Commands.UpdateAssumption;

public sealed record SaveAssumptionBody(decimal Value, DateOnly AsOf, string Source);
