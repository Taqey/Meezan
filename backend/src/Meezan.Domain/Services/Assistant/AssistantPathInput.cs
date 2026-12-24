using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Services.Assistant;

public sealed record AssistantPathInput(
    bool SetupDone,
    decimal UsualSurplus,
    decimal Saved,
    decimal Target,
    int Commitments,
    decimal MonthlyReserve,
    double TopDebtRate,
    int Answered,
    int TotalQuestions,
    RiskBand? Band = null);
