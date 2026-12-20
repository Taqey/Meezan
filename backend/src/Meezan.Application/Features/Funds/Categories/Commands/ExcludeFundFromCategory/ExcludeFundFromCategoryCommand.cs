using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Categories.Commands.ExcludeFundFromCategory;

public sealed record ExcludeFundFromCategoryCommand(int FundId, int CategoryId) : IRequest<ApiResponse>, ITransactionalCommand, IInvalidatesFundCatalog;
