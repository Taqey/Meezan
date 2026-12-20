using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Sync.Commands.BackfillFundLogos;

public sealed record BackfillFundLogosCommand : IRequest<ApiResponse<BackfillFundLogosResultDto>>, IInvalidatesFundCatalog;
