using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Types.Commands.ReorderFundTypes;

public sealed record ReorderFundTypesCommand(List<int>? OrderedIds) : IRequest<ApiResponse<ReorderFundTypesResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
