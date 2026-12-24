using Meezan.Domain.Enums.Money;

namespace Meezan.Domain.Services.MoneyFacts;

public sealed record IncomeFact(IncomeKind Kind, decimal? UsualAmount = null, int? FromDay = null, int? ToDay = null);
