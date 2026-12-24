using Meezan.Domain.Enums.Shariah;

namespace Meezan.Domain.Services.Shariah;

/// <summary>What one source or one standard says.</summary>
public sealed record ShariahView(string Key, OpinionState State);
