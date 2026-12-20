using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Types.Commands.DeleteFundType;

public sealed record DeleteFundTypeCommand(int Id, bool Confirm = false) : IRequest<ApiResponse<DeleteFundTypeResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
