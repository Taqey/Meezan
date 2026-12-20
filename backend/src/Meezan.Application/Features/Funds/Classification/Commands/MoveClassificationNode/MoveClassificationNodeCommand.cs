using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Classification.Dtos;

namespace Meezan.Application.Features.Funds.Classification.Commands.MoveClassificationNode;

public sealed record MoveClassificationNodeCommand(int Id, int? NewParentId) : IRequest<ApiResponse<AdminClassificationNodeDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
