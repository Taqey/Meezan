using MediatR;
using Meezan.Application.Common.Interfaces.Security;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Auth.Dtos;

namespace Meezan.Application.Features.Auth.Commands.SendEmailVerification;

public sealed class SendEmailVerificationCommandHandler
    : IRequestHandler<SendEmailVerificationCommand, ApiResponse<SendEmailVerificationResponseDto>>
{
    private readonly IIdentityAuthService _auth;
    private readonly ICurrentUser _currentUser;

    public SendEmailVerificationCommandHandler(IIdentityAuthService auth, ICurrentUser currentUser)
    {
        _auth = auth;
        _currentUser = currentUser;
    }

    public Task<ApiResponse<SendEmailVerificationResponseDto>> Handle(
        SendEmailVerificationCommand request,
        CancellationToken cancellationToken)
        => _auth.SendEmailVerificationAsync(_currentUser.UserId, cancellationToken);
}
