using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Types.Commands.ClearFundType;

public sealed record ClearFundTypeCommand(int FundId) : IRequest<ApiResponse<ClearFundTypeResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
