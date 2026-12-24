using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Application.Features.Users.Common.Dtos;
using Meezan.Domain.Entities.Users;

namespace Meezan.Application.Features.Users.Commands.UpdateSettings;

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
