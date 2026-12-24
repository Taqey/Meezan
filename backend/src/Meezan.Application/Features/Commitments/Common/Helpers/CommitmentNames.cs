using Meezan.Application.Common.Text;
using Meezan.Domain.Services.MoneyFacts;

namespace Meezan.Application.Features.Commitments.Common.Helpers;

public static class CommitmentNames
{
    /// <summary>The user's own name for it, or its type in the language of the request.</summary>
    public static string Of(CommitmentFact commitment) => commitment.Name ?? Messages.Get($"Commitment_{commitment.Type}");
}
