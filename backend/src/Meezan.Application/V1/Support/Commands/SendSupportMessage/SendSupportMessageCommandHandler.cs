using MediatR;
using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common;
using Meezan.Application.V1.Common.Text;
using Meezan.Domain.App;

namespace Meezan.Application.V1.Support.Commands.SendSupportMessage;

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
