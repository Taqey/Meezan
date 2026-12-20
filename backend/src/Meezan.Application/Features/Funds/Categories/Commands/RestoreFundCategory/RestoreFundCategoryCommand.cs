using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Funds.Categories.Commands.RestoreFundCategory;

public sealed record RestoreFundCategoryCommand(int Id) : IRequest<ApiResponse<FundCategory>>, ITransactionalCommand, IInvalidatesFundCatalog;
