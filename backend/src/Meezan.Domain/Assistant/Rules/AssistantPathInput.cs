namespace Meezan.Domain.Assistant.Rules;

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
