using Meezan.Domain.Enums.Users;

namespace Meezan.Domain.Entities.Users;

public sealed class UserSettings
{
    public required string UserId { get; init; }
    public AppLanguage Language { get; set; }
    public AppTheme Theme { get; set; } = AppTheme.System;
    public bool HideAmounts { get; set; }
    public bool NotifyDueDates { get; set; } = true;
    public bool NotifyOverspend { get; set; } = true;
    public bool NotifyPayday { get; set; } = true;
    public DateTime UpdatedAt { get; set; }
}
