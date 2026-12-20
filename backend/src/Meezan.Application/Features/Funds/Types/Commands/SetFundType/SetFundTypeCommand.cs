using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Types.Commands.SetFundType;

public sealed record SetFundTypeCommand(int FundId, int TypeId) : IRequest<ApiResponse<SetFundTypeResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
