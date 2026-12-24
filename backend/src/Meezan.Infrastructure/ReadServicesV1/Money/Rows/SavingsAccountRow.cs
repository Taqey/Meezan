using Meezan.Application.Features.Savings.Common.Dtos;
using Meezan.Domain.Money;

namespace Meezan.Infrastructure.ReadServicesV1.Money.Rows;

internal sealed class SavingsAccountRow
{
    public long Id { get; init; }
    public SavingsKind Kind { get; init; }
    public decimal Amount { get; init; }
    public string? Place { get; init; }
    public DateOnly? MaturesOn { get; init; }
    public bool CountsForEmergency { get; init; }

    public SavingsDto ToDto() => new(Kind, Amount, Id, CountsForEmergency, Place, MaturesOn);
}
