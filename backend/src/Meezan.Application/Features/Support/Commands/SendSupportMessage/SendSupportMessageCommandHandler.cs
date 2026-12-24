using MediatR;
using Meezan.Application.Common;
using Meezan.Application.Common.Interfaces.Repositories;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;
using Meezan.Domain.Entities.Platform;

namespace Meezan.Application.Features.Support.Commands.SendSupportMessage;

public sealed class SendSupportMessageCommandHandler(IUnitOfWork work, ICurrentUser currentUser, TimeProvider time) : IRequestHandler<SendSupportMessageCommand, ApiResponse>
{
    public async Task<ApiResponse> Handle(SendSupportMessageCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        work.System.Add(new SupportMessage { UserId = currentUser.RequiredId(), Topic = body.Topic, Message = body.Message.Trim(), About = body.About, CreatedAt = time.UtcNow() });
        await work.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success(Messages.MessageSent);
    }
}
