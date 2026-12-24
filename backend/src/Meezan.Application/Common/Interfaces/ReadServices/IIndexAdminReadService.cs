using Meezan.Application.Common.Models;
using Meezan.Application.Features.Indices.Queries.GetAdminIndices;
using Meezan.Application.Features.Indices.Queries.GetIndexMembers;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IIndexAdminReadService
{
    Task<IReadOnlyList<AdminIndexDto>> GetIndicesAsync(CancellationToken cancellationToken = default);

    /// <summary>Heaviest first. Null when there is no such index.</summary>
    Task<PageDto<AdminIndexMemberDto>?> GetMembersAsync(string code, int page, int pageSize, CancellationToken cancellationToken = default);
}
