using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Users;

namespace Meezan.Application.Features.Support.Commands.RegisterDevice;

public sealed class RegisterDeviceCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<RegisterDeviceCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(RegisterDeviceCommand request, CancellationToken cancellationToken)
    {
        var (body, userId, now) = (request.Body, currentUser.RequiredId(), time.UtcNow());
        if (await work.Accounts.GetDeviceAsync(body.Token, cancellationToken) is { } device) (device.UserId, device.Platform, device.LastSeenAt) = (userId, body.Platform, now);
        else work.Accounts.Add(new DeviceToken { UserId = userId, Token = body.Token, Platform = body.Platform, CreatedAt = now, LastSeenAt = now });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.Saved);
    }
}
