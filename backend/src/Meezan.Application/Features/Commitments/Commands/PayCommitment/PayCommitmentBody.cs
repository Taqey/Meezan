namespace Meezan.Application.Features.Commitments.Commands.PayCommitment;

/// <param name="Amount">Credit cards only: what was really paid this month.</param>
public sealed record PayCommitmentBody(decimal? Amount = null);
