using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Categories.Commands.DeleteFundCategory;

public sealed record DeleteFundCategoryCommand(int Id, bool Confirm = false) : IRequest<ApiResponse<DeleteFundCategoryResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
