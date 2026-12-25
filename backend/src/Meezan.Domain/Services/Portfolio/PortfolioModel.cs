namespace Meezan.Domain.Services.Portfolio;

/// <summary>What the model assumes about how shares move together.</summary>
public enum PortfolioModel
{
    /// <summary>Only through the index: each by its beta.</summary>
    SingleIndex,

    /// <summary>Every pair equally: by their average correlation.</summary>
    ConstantCorrelation
}
