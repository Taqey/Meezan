namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public readonly record struct PricePoint(DateOnly Day, decimal Price);
