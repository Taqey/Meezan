using Meezan.Application.V1.Contracts.Admin;
using Meezan.Application.V1.Contracts.Common;

namespace Meezan.Application.V1.Admin.Indices.ReadServices;

public interface IIndexAdminReadService
{
    Task<IReadOnlyList<AdminIndexDto>> GetIndicesAsync(CancellationToken cancellationToken = default);

    /// <summary>Heaviest first. Null when there is no such index.</summary>
    Task<PageDto<AdminIndexMemberDto>?> GetMembersAsync(string code, int page, int pageSize, CancellationToken cancellationToken = default);
}
