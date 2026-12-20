using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Categories.Commands.MergeFundCategories;

public sealed record MergeFundCategoriesCommand(int SourceCategoryId, int TargetCategoryId) : IRequest<ApiResponse<MergeFundCategoriesResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
