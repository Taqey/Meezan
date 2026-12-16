using MediatR;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Interfaces.Repositories.Shariah;
using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Results;
using Meezan.Application.Common.Services.Shariah;
using Microsoft.Extensions.Logging;

namespace Meezan.Application.Features.Shariah.Commands.RecomputeVerdicts;

public record RecomputeVerdictsCommand : IRequest<Result<RecomputeVerdictsResult>>;
