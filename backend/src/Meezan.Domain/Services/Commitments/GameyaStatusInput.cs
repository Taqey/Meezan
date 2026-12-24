using Meezan.Domain.ValueObjects;

namespace Meezan.Domain.Services.Commitments;

public sealed record GameyaStatusInput(DateOnly Today, decimal Amount, bool PaidThisMonth, GameyaTerms Gameya);
