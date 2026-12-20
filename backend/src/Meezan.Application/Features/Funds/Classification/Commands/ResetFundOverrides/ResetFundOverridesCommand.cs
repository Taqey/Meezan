using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Classification.Commands.ResetFundOverrides;

public sealed record ResetFundOverridesCommand(int FundId) : IRequest<ApiResponse<ResetFundOverridesResultDto>>, ITransactionalCommand, IInvalidatesFundCatalog;
