using MediatR;
using Meezan.Application.Common.Results;
using Meezan.Application.Features.Funds.Sync.Dtos;

namespace Meezan.Application.Features.Funds.Sync.Commands.BackfillFundPriceHistory;

public sealed record FetchFundMissingPricesCommand(int FundId, string TriggeredBy = "Admin", bool BypassCooldown = false)
    : IRequest<Result<FetchFundMissingPricesResultDto>>;
