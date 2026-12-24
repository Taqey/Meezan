using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Admin.Reference.ReadServices;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Reference.Queries.GetReference;

public sealed class GetReferenceQueryHandler(IReferenceAdminReadService reference) : IRequestHandler<GetReferenceQuery, ApiResponse<AdminReferenceDto>>
{
    public async Task<ApiResponse<AdminReferenceDto>> Handle(GetReferenceQuery request, CancellationToken cancellationToken) =>
        ApiResponse<AdminReferenceDto>.Success(await reference.GetAsync(cancellationToken), Messages.Done);
}
