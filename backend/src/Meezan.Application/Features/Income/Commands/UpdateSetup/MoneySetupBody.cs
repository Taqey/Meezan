using Meezan.Application.Features.Income.Common.Dtos;

namespace Meezan.Application.Features.Income.Commands.UpdateSetup;

/// <summary>Only the answered part is sent.</summary>
public sealed record MoneySetupBody(
    decimal? UsualIncome = null,
    PaydayDto? Payday = null,
    bool? SalaryArrived = null,
    decimal? Essentials = null,
    bool? NoCommitments = null,
    bool? SavingsDone = null);
