using Meezan.Application.Features.Commitments.Common.Dtos;

namespace Meezan.Application.Features.Savings.Common.Dtos;

/// <summary>Money that is in hand now and is not income.</summary>
/// <param name="Debt">How borrowed money is paid back. Without it, once next month.</param>
public sealed record CoverBody(
    CoverSource From,
    decimal Amount,
    long? SourceId = null,
    CommitmentBody? Debt = null);
