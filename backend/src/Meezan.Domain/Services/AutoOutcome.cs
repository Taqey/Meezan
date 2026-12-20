using Meezan.Domain.Entities;
using Meezan.Domain.Models;

namespace Meezan.Domain.Services;

internal sealed class AutoOutcome
{
    public FundClassificationNode? Node;
    public EffectiveClassification? Result;
    public string? Conflict;
    public bool NoSignal;
}
