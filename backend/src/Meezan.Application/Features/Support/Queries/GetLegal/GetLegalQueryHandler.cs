using MediatR;
using Meezan.Application.Common.Interfaces.ReadServices;
using Meezan.Application.Common.Models;
using Meezan.Application.Common.Text;

namespace Meezan.Application.Features.Support.Queries.GetLegal;

public sealed class GetLegalQueryHandler(ILegalReadService legal) : IRequestHandler<GetLegalQuery, ApiResponse<LegalDocumentDto>>
{
    public async Task<ApiResponse<LegalDocumentDto>> Handle(GetLegalQuery request, CancellationToken cancellationToken) =>
        await legal.GetAsync(request.Kind, cancellationToken) is { } document ? ApiResponse<LegalDocumentDto>.Success(document, Messages.Done) : ApiResponse<LegalDocumentDto>.NotFound(Messages.NotFound);
}
