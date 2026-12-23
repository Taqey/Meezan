namespace Meezan.Domain.Money.Rules.Facts;

public sealed record IncomeFact(IncomeKind Kind, decimal? UsualAmount = null, int? FromDay = null, int? ToDay = null);
