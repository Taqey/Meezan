using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Indices;
using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Application.Features.Stocks.DTOs;
using Meezan.Application.Features.Stocks.Services;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Stocks.Commands.AddStockToIndex;

public sealed class AddStockToIndexCommandHandler : IRequestHandler<AddStockToIndexCommand, ApiResponse<ConstituentManagementItemDto>>
{
    private readonly IStockRepository _stockRepository;
    private readonly IIndexRepository _indexRepository;
    private readonly IShariahComplianceRepository _complianceRepository;
    private readonly IStockShariahMetricsRepository _metricsRepository;
    private readonly IShariahSourceOpinionRepository _opinionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public AddStockToIndexCommandHandler(
        IStockRepository stockRepository,
        IIndexRepository indexRepository,
        IShariahComplianceRepository complianceRepository,
        IStockShariahMetricsRepository metricsRepository,
        IShariahSourceOpinionRepository opinionRepository,
        IUnitOfWork unitOfWork)
    {
        _stockRepository = stockRepository;
        _indexRepository = indexRepository;
        _complianceRepository = complianceRepository;
        _metricsRepository = metricsRepository;
        _opinionRepository = opinionRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<ConstituentManagementItemDto>> Handle(AddStockToIndexCommand request, CancellationToken cancellationToken)
    {
        var stock = await _stockRepository.GetByIdAsync(request.StockId, cancellationToken);
        if (stock is null)
        {
            return ApiResponse<ConstituentManagementItemDto>.NotFound("Stock not found.");
        }

        var index = await _indexRepository.GetByIdAsync(request.IndexId, cancellationToken);
        if (index is null)
        {
            return ApiResponse<ConstituentManagementItemDto>.NotFound("Index not found.");
        }

        var existing = await _indexRepository.GetConstituentAsync(request.StockId, request.IndexId, cancellationToken);
        if (existing is not null)
        {
            return ApiResponse<ConstituentManagementItemDto>.Success(new ConstituentManagementItemDto(
                existing.Id, request.StockId, stock.Ticker,
                stock.NameAr, request.IndexId, index.Code, existing.Weight, existing.EffectiveDate));
        }

        // Sector weights are dynamic only — never store weight for sectoral indices.
        bool isSectoral = string.Equals(index.Code, "SECTORAL-INDICES", StringComparison.OrdinalIgnoreCase);

        var constituent = new IndexConstituent
        {
            StockId = request.StockId,
            IndexId = request.IndexId,
            Weight = isSectoral ? null : request.Weight,
            EffectiveDate = request.EffectiveDate ?? DateTime.UtcNow.Date
        };

        await _indexRepository.AddConstituentAsync(constituent, cancellationToken);

        // EGX33 membership is an overall-verdict input: recompute that stock only,
        // in the same operation. Other indices never change the signal.
        if (ShariahStatusResolver.IsShariahIndexCode(index.Code))
        {
            await StockIndexOverallRecomputer.RecomputeOverallAsync(
                request.StockId,
                isShariahIndexMember: true,
                _complianceRepository,
                _metricsRepository,
                _opinionRepository,
                cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<ConstituentManagementItemDto>.Success(new ConstituentManagementItemDto(
            constituent.Id, request.StockId, stock.Ticker,
            stock.NameAr, request.IndexId, index.Code, constituent.Weight, constituent.EffectiveDate));
    }
}
