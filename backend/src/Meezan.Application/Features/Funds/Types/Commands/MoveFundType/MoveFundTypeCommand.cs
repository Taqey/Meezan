using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Types.Commands.MoveFundType;

public sealed record MoveFundTypeCommand(int FundId, int? TargetTypeId) : IRequest<ApiResponse<MoveFundTypeResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
