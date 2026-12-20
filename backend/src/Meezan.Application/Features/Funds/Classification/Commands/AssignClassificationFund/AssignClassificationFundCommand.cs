using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Classification.Commands.AssignClassificationFund;

public sealed record AssignClassificationFundCommand(int FundId, int NodeId, string? Reason) : IRequest<ApiResponse<AssignClassificationFundResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
