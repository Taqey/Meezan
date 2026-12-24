namespace Meezan.Domain.Services.Budget;

/// <param name="Emergency">Never more than what is there after the commitments.</param>
public sealed record DivideMoneyResult(decimal Reserved, decimal Emergency, decimal Left, decimal ToCover);
