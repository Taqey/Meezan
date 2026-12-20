using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Types.Commands.MergeFundTypes;

public sealed record MergeFundTypesCommand(int SourceId, int TargetId) : IRequest<ApiResponse<MergeFundTypesResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
