namespace Meezan.Application.Features.DataSources.Common.Models;

/// <summary>How a stored history stands beside the one of the source.</summary>
public enum HistoryVerdict
{
    /// <summary>The same prices, up to a cent here and there.</summary>
    Same,

    /// <summary>Apart by a ratio that is constant between a few days: the source corrected old prices for bonus shares or a split.</summary>
    Stepped,

    /// <summary>Apart on many days without a rule. A person has to decide.</summary>
    NoPattern,

    /// <summary>The source itself has a break it did not correct, or begins later than ours.</summary>
    SourceBroken
}
