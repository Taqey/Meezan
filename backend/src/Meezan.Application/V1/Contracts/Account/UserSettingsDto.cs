using Meezan.Domain.App;

namespace Meezan.Application.V1.Contracts.Account;

public sealed record UserSettingsDto(
    AppLanguage Lang,
    AppTheme Theme,
    bool HideAmounts,
    bool NotifyDueDates,
    bool NotifyOverspend,
    bool NotifyPayday);
