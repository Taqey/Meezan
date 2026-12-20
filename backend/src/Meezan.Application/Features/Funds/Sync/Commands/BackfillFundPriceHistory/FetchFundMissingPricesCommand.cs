using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.BackfillFundPriceHistory;

public sealed record FetchFundMissingPricesCommand(int FundId, string TriggeredBy = "Admin", bool BypassCooldown = false)
    : IRequest<ApiResponse<FetchFundMissingPricesResultDto>>;
