using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Funds;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Results;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Details.Commands.UpdateAdminFundDetails;

public sealed class UpdateAdminFundDetailsCommandHandler : IRequestHandler<UpdateAdminFundDetailsCommand, ApiResponse<Fund>>
{
    private readonly IFundRepository _fundRepo;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateAdminFundDetailsCommandHandler(
        IFundRepository fundRepo,
        IUnitOfWork unitOfWork)
    {
        _fundRepo = fundRepo;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<Fund>> Handle(UpdateAdminFundDetailsCommand request, CancellationToken cancellationToken)
    {
        var fund = await _fundRepo.GetByIdAsync(request.Id, cancellationToken);
        if (fund == null)
        {
            return ApiResponse<Fund>.NotFound($"الصندوق رقم '{request.Id}' غير موجود.");
        }

        var trimmedNameAr = request.NameAr?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(trimmedNameAr))
        {
            return ApiResponse<Fund>.Failure("الاسم الكامل للصندوق مطلوب.", ErrorType.Validation);
        }

        if (trimmedNameAr.Length > 250)
        {
            return ApiResponse<Fund>.Failure("الاسم الكامل لا يمكن أن يتجاوز 250 حرفاً.", ErrorType.Validation);
        }

        var trimmedDisplayName = request.DisplayName?.Trim() ?? string.Empty;
        if (trimmedDisplayName.Length > 250)
        {
            return ApiResponse<Fund>.Failure("اسم العرض لا يمكن أن يتجاوز 250 حرفاً.", ErrorType.Validation);
        }

        var descriptionAr = request.DescriptionAr ?? string.Empty;
        if (descriptionAr.Length > 10000)
        {
            return ApiResponse<Fund>.Failure("وصف الصندوق لا يمكن أن يتجاوز 10000 حرف.", ErrorType.Validation);
        }

        fund.NameAr = trimmedNameAr;
        fund.DisplayName = trimmedDisplayName;
        fund.DescriptionAr = descriptionAr;
        fund.IsNameManuallyEdited = true;
        fund.IsDescriptionManuallyEdited = true;
        fund.UpdatedAt = DateTime.UtcNow;

        _fundRepo.Update(fund);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<Fund>.Success(fund);
    }
}

