using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Classification.Commands.ResetFundOverrides;

public sealed class ResetFundOverridesCommandHandler : IRequestHandler<ResetFundOverridesCommand, ApiResponse<ResetFundOverridesResultDto>>
{
    private readonly IFundRepository _fundRepo;
    private readonly IFundCategoryOverrideRepository _overrideRepo;
    private readonly IFundCategoryChangeLogRepository _changeLogRepo;
    private readonly IUnitOfWork _unitOfWork;

    public ResetFundOverridesCommandHandler(
        IFundRepository fundRepo,
        IFundCategoryOverrideRepository overrideRepo,
        IFundCategoryChangeLogRepository changeLogRepo,
        IUnitOfWork unitOfWork)
    {
        _fundRepo = fundRepo;
        _overrideRepo = overrideRepo;
        _changeLogRepo = changeLogRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ResetFundOverridesResultDto>> Handle(ResetFundOverridesCommand request, CancellationToken cancellationToken)
    {
        var fund = await _fundRepo.GetByIdAsync(request.FundId, cancellationToken);
        if (fund == null)
        {
            return ApiResponse<ResetFundOverridesResultDto>.NotFound("FundNotFound");
        }

        var manual = (await _overrideRepo.GetByFundIdAsync(request.FundId, cancellationToken))
            .Where(o => o.CreatedBy != "AutoSync")
            .ToList();

        foreach (var o in manual)
        {
            _overrideRepo.Delete(o);
            await _changeLogRepo.AddAsync(new FundCategoryChangeLog
            {
                FundId = request.FundId,
                CategoryId = o.CategoryId,
                Action = CategoryChangeAction.ResetToAuto,
                PerformedBy = "admin",
                Reason = "Reset fund to auto",
                CreatedAt = DateTime.UtcNow
            }, cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<ResetFundOverridesResultDto>.Success(new ResetFundOverridesResultDto("Fund reset to auto", manual.Count));
    }
}
