using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Users.Common.Dtos;

public sealed record UserSettingsDto(
    AppLanguage Lang,
    AppTheme Theme,
    bool HideAmounts,
    bool NotifyDueDates,
    bool NotifyOverspend,
    bool NotifyPayday);
