using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Services.Shariah;

public sealed record ShariahStandardCheck(ShariahStandard Standard, OpinionState Income, OpinionState Debt, OpinionState Result);
