using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Support.Queries.GetAdminSupportMessages;

public sealed class GetAdminSupportMessagesQueryHandler(ISupportAdminReadService support)
    : IRequestHandler<GetAdminSupportMessagesQuery, ApiResponse<PageDto<AdminSupportMessageDto>>>
{
    public async Task<ApiResponse<PageDto<AdminSupportMessageDto>>> Handle(GetAdminSupportMessagesQuery request, CancellationToken cancellationToken) =>
        ApiResponse<PageDto<AdminSupportMessageDto>>.Success(
            await support.GetMessagesAsync(request.Status, request.Topic, request.Q, request.Page, request.PageSize, cancellationToken),
            Messages.Done);
}
