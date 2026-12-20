using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.BackfillFundPriceHistory;

public sealed record BackfillFundPriceHistoryCommand(bool DryRun = true, int? SpecificFundId = null)
    : IRequest<ApiResponse<FundPriceHistoryBackfillResultDto>>, IInvalidatesFundPrices;
