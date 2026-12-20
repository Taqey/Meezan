using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Categories.Commands.ResetFundCategoryOverride;

public sealed record ResetFundCategoryOverrideCommand(int FundId, int CategoryId) : IRequest<ApiResponse>, ITransactionalCommand, IInvalidatesFundCatalog;
