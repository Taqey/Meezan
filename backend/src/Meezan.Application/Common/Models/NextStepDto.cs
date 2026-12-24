using Meezan.Domain.Money.Rules;

namespace Meezan.Application.Common.Models;

public sealed record NextStepDto(
    StepCode Code,
    decimal? Amount = null,
    string? Name = null,
    decimal? Rate = null,
    DateOnly? On = null,
    decimal? SavingsExpected = null,
    decimal? SavingsTarget = null);
