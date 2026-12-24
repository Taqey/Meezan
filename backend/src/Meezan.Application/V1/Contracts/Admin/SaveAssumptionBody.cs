namespace Meezan.Application.V1.Contracts.Admin;

public sealed record SaveAssumptionBody(decimal Value, DateOnly AsOf, string Source);
