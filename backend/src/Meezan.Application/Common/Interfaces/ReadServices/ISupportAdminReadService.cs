using Meezan.Application.Common.Models;
using Meezan.Application.Features.Support.Queries.GetAdminSupportMessages;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface ISupportAdminReadService
{
    Task<PageDto<AdminSupportMessageDto>> GetMessagesAsync(
        string? status,
        string? topic,
        string? q,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
