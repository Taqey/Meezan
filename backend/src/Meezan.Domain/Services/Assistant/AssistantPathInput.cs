using Meezan.Domain.Enums.Assistant;

namespace Meezan.Domain.Services.Assistant;

/// <param name="CommitmentsDone">Everything of this month is paid or set aside.</param>
/// <param name="EmergencyDone">This month's emergency part moved.</param>
public sealed record AssistantPathInput(
    bool SetupDone,
    decimal UsualSurplus,
    decimal Saved,
    decimal Target,
    int Commitments,
    decimal MonthlyReserve,
    double TopDebtRate,
    bool CommitmentsDone,
    bool EmergencyDone,
    int Answered,
    int TotalQuestions,
    RiskBand? Band = null);
