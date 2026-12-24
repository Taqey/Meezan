namespace Meezan.Domain.Services.Commitments;

public sealed record DuePayment(string Name, decimal Amount, DateOnly On);
