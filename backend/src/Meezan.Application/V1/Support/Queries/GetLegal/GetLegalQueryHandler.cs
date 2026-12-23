using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Text;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Application.V1.Support.ReadServices;

namespace Meezan.Application.V1.Support.Queries.GetLegal;

public sealed class GetLegalQueryHandler(ILegalReadService legal) : IRequestHandler<GetLegalQuery, ApiResponse<LegalDocumentDto>>
{
    public async Task<ApiResponse<LegalDocumentDto>> Handle(GetLegalQuery request, CancellationToken cancellationToken) =>
        await legal.GetAsync(request.Kind, cancellationToken) is { } document ? ApiResponse<LegalDocumentDto>.Success(document, Messages.Done) : ApiResponse<LegalDocumentDto>.NotFound(Messages.NotFound);
}
