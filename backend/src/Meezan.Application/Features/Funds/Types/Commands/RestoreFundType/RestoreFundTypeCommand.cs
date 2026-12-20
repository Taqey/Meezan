using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Types.Commands.RestoreFundType;

public sealed record RestoreFundTypeCommand(int Id) : IRequest<ApiResponse<FundTypeDefinition>>, ITransactionalCommand, IInvalidatesFundCatalog;
