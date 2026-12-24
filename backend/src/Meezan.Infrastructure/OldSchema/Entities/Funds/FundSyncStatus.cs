namespace Meezan.Infrastructure.OldSchema.Entities.Funds;

public enum FundSyncStatus
{
    Running = 0,
    Success = 1,
    Partial = 2, // some funds failed
    Failed = 3
}
