namespace Meezan.Application.Features.DataSources.Common.Models;

public enum StockHistoryOutcome
{
    Found,

    /// <summary>The source has no such share.</summary>
    Unknown,

    /// <summary>It did not answer in time, or the connection broke.</summary>
    NoAnswer,

    /// <summary>It said no. Nothing more is asked in this run.</summary>
    Refused
}
