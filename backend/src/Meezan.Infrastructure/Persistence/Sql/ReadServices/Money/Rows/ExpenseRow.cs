using Meezan.Application.Features.Expenses.Common.Dtos;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class ExpenseRow
{
    public long Id { get; init; }
    public string ClientId { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public int CategoryId { get; init; }
    public DateOnly On { get; init; }
    public string? Note { get; init; }

    public ExpenseDto ToDto() => new(Id, ClientId, Amount, CategoryId, On, Note);
}
