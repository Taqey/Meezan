using MediatR;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Queries.PreviewFundHistoricalData;

public sealed record PreviewFundHistoricalDataQuery(int? FundId = null) : IRequest<HistoricalDataPreviewResultDto>;
