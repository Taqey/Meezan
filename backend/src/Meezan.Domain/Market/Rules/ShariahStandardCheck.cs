namespace Meezan.Domain.Market.Rules;

public sealed record ShariahStandardCheck(ShariahStandard Standard, OpinionState Income, OpinionState Debt, OpinionState Result);
