namespace Meezan.Application.Common.Models;

public enum FoundFundState
{
    /// <summary>We have it under the same code.</summary>
    Ours,

    /// <summary>Told to the admin once, and waiting.</summary>
    Reported,

    /// <summary>The admin said it is one of ours.</summary>
    Same,

    /// <summary>The admin does not want it.</summary>
    Ignored
}
