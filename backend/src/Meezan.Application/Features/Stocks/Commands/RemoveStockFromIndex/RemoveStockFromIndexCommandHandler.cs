using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Indices;
using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Common.Services.Shariah;
using Meezan.Application.Features.Stocks.Services;
using Meezan.Domain.Entities;
using Meezan.Domain.Enums;

namespace Meezan.Application.Features.Stocks.Commands.RemoveStockFromIndex;

public sealed class RemoveStockFromIndexCommandHandler : IRequestHandler<RemoveStockFromIndexCommand, ApiResponse>
{
    private readonly IStockRepository _stockRepository;
    private readonly IIndexRepository _indexRepository;
    private readonly IShariahComplianceRepository _complianceRepository;
    private readonly IStockShariahMetricsRepository _metricsRepository;
    private readonly IShariahSourceOpinionRepository _opinionRepository;
    private readonly IUnitOfWork _unitOfWork;

    public RemoveStockFromIndexCommandHandler(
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

    public async Task<ApiResponse> Handle(RemoveStockFromIndexCommand request, CancellationToken cancellationToken)
    {
        var constituent = await _indexRepository.GetConstituentWithIndexAsync(request.StockId, request.IndexId, cancellationToken);
        if (constituent is null)
        {
            return ApiResponse.NotFound($"Constituent for stock {request.StockId} and index {request.IndexId} not found.");
        }

        var wasShariah = constituent.Index != null
            && ShariahStatusResolver.IsShariahIndexCode(constituent.Index.Code);

        _indexRepository.RemoveConstituent(constituent);

        if (wasShariah)
        {
            await StockIndexOverallRecomputer.RecomputeOverallAsync(
                request.StockId,
                isShariahIndexMember: false,
                _complianceRepository,
                _metricsRepository,
                _opinionRepository,
                cancellationToken);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return ApiResponse.Success();
    }
}
