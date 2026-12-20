using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Settings.Commands.DeleteSetting;

public sealed class DeleteSettingCommandHandler : IRequestHandler<DeleteSettingCommand, ApiResponse>
{
    private const string PublicCacheKey = "v1:settings:public";

    private readonly ISiteSettingRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMarketCacheService _cache;

    public DeleteSettingCommandHandler(
        ISiteSettingRepository repo,
        IUnitOfWork unitOfWork,
        IMarketCacheService cache)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<ApiResponse> Handle(
        DeleteSettingCommand request,
        CancellationToken cancellationToken)
    {
        var existing = await _repo.GetByKeyAsync(request.Key, cancellationToken);
        if (existing is null)
            return ApiResponse.Failure("Setting not found.");

        _repo.Remove(existing);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _cache.RemoveAsync(PublicCacheKey, cancellationToken);
        return ApiResponse.Success("Setting deleted.");
    }
}
