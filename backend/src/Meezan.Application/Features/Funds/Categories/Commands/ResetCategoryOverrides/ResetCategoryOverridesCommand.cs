using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Categories.Commands.ResetCategoryOverrides;

public sealed record ResetCategoryOverridesCommand(int CategoryId) : IRequest<ApiResponse<ResetCategoryOverridesResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
