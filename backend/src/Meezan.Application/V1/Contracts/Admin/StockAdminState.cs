namespace Meezan.Application.V1.Contracts.Admin;

/// <summary>What needs a person's attention: replaces the old data status and the removal candidates.</summary>
public enum StockAdminState { Ok, Inactive, NoPrice, Stale }
