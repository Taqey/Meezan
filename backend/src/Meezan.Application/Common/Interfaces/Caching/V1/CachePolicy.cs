namespace Meezan.Application.Common.Interfaces.Caching.V1;

public enum CachePolicy
{
    /// <summary>Lists with prices: 5 minutes in memory, 12 hours in Redis.</summary>
    Market,

    /// <summary>One stock or fund: 5 minutes in memory, 12 hours in Redis.</summary>
    Detail,

    /// <summary>Price history: 30 minutes in memory, 24 hours in Redis.</summary>
    History,

    /// <summary>Shariah, sectors, categories, texts: 1 hour in memory, 7 days in Redis.</summary>
    Reference,

    /// <summary>One user's data: 1 minute, and it never leaves this process.</summary>
    User
}
