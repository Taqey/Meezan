using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Classification.Dtos;

namespace Meezan.Application.Features.Funds.Classification.Commands.BulkRemoveClassificationFunds;

public sealed record BulkRemoveClassificationFundsCommand(
    int NodeId,
    List<int>? FundIds,
    int? DestinationNodeId,
    bool ResetToAuto) : IRequest<ApiResponse<BulkRemoveFundsResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
