using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Settings.Queries.GetReference;

public sealed class GetReferenceQueryHandler(IReferenceAdminReadService reference) : IRequestHandler<GetReferenceQuery, ApiResponse<AdminReferenceDto>>
{
    public async Task<ApiResponse<AdminReferenceDto>> Handle(GetReferenceQuery request, CancellationToken cancellationToken) =>
        ApiResponse<AdminReferenceDto>.Success(await reference.GetAsync(cancellationToken), Messages.Done);
}
