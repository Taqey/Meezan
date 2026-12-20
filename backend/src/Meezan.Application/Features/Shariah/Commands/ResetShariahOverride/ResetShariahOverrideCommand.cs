using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Commands.ResetShariahOverride;

public sealed record ResetShariahOverrideCommand(string Ticker, string FieldName)
    : IRequest<ApiResponse<ShariahOverridesDto>>;
