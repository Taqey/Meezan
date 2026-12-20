using MediatR;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Models;

namespace Meezan.Application.Features.Funds.Classification.Commands.SeedMigrateClassification;

public sealed class SeedMigrateClassificationCommandHandler : IRequestHandler<SeedMigrateClassificationCommand, ApiResponse<ClassificationMigrationReport>>
{
    private readonly IFundClassificationService _classification;

    public SeedMigrateClassificationCommandHandler(IFundClassificationService classification)
    {
        _classification = classification;
    }

    public async Task<ApiResponse<ClassificationMigrationReport>> Handle(SeedMigrateClassificationCommand request, CancellationToken cancellationToken)
    {
        return ApiResponse<ClassificationMigrationReport>.Success(await _classification.EnsureSeedAndMigrateAsync("admin", cancellationToken));
    }
}
