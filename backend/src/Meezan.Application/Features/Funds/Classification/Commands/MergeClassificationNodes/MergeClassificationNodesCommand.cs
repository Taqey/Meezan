using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Classification.Commands.MergeClassificationNodes;

public sealed record MergeClassificationNodesCommand(int SourceId, int TargetId) : IRequest<ApiResponse<MergeClassificationNodesResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
