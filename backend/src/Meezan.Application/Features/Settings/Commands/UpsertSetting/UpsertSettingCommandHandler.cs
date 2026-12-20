using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.System;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Settings.Commands.UpsertSetting;

public sealed class UpsertSettingCommandHandler
    : IRequestHandler<UpsertSettingCommand, ApiResponse<SystemSetting>>
{
    private const string PublicCacheKey = "v1:settings:public";

    private readonly ISiteSettingRepository _repo;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMarketCacheService _cache;

    public UpsertSettingCommandHandler(
        ISiteSettingRepository repo,
        IUnitOfWork unitOfWork,
        IMarketCacheService cache)
    {
        _repo = repo;
        _unitOfWork = unitOfWork;
        _cache = cache;
    }

    public async Task<ApiResponse<SystemSetting>> Handle(
        UpsertSettingCommand request,
        CancellationToken cancellationToken)
    {
        var key = request.Key?.Trim();
        if (string.IsNullOrWhiteSpace(key))
            return ApiResponse<SystemSetting>.Failure("Setting key is required.");

        var existing = await _repo.GetByKeyAsync(key, cancellationToken);
        if (existing is null)
        {
            existing = new SystemSetting
            {
                Key = key,
                Value = request.Value?.Trim() ?? string.Empty,
                Description = request.Description?.Trim(),
                UpdatedAt = DateTime.UtcNow
            };
            _repo.Add(existing);
        }
        else
        {
            existing.Value = request.Value?.Trim() ?? string.Empty;
            if (request.Description is not null)
                existing.Description = request.Description.Trim();
            existing.UpdatedAt = DateTime.UtcNow;
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        await _cache.RemoveAsync(PublicCacheKey, cancellationToken);
        return ApiResponse<SystemSetting>.Success(existing);
    }
}
