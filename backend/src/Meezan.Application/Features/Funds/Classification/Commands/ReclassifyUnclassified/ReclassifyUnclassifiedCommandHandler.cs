using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Models;

namespace Meezan.Application.Features.Funds.Classification.Commands.ReclassifyUnclassified;

public sealed class ReclassifyUnclassifiedCommandHandler : IRequestHandler<ReclassifyUnclassifiedCommand, ApiResponse<ReclassifyResult>>
{
    private readonly IFundClassificationService _classification;

    public ReclassifyUnclassifiedCommandHandler(IFundClassificationService classification)
    {
        _classification = classification;
    }

    public async Task<ApiResponse<ReclassifyResult>> Handle(ReclassifyUnclassifiedCommand request, CancellationToken cancellationToken)
    {
        return ApiResponse<ReclassifyResult>.Success(await _classification.ReclassifyUnclassifiedAsync("admin", cancellationToken));
    }
}
