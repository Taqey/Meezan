using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Domain.App;

namespace Meezan.Application.V1.Account.Commands.UpdateSettings;

public sealed class UpdateSettingsCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<UpdateSettingsCommand, ApiResponse<UserSettingsDto>>
{
    public async Task<ApiResponse<UserSettingsDto>> Handle(UpdateSettingsCommand request, CancellationToken cancellationToken)
    {
        var (body, userId) = (request.Body, currentUser.RequiredId());
        var settings = await work.Settings.GetAsync(userId, cancellationToken);
        if (settings is null) work.Settings.Add(settings = new UserSettings { UserId = userId });

        (settings.Language, settings.Theme, settings.HideAmounts) = (body.Lang, body.Theme, body.HideAmounts);
        (settings.NotifyDueDates, settings.NotifyOverspend, settings.NotifyPayday, settings.UpdatedAt) = (body.NotifyDueDates, body.NotifyOverspend, body.NotifyPayday, time.UtcNow());
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse<UserSettingsDto>.Success(body, Messages.Saved);
    }
}
