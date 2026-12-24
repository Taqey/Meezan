using Meezan.Application.Common.Models;

namespace Meezan.Application.Common.Events;

/// <summary>What the check for new funds, or an admin, decided about funds of the source.</summary>
public sealed record FundsFound(IReadOnlyList<FoundFund> Funds, DateTime At) : OutboxEvent;
