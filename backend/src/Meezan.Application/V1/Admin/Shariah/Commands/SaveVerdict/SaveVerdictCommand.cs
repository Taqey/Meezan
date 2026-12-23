using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Commands.SaveVerdict;

public sealed record SaveVerdictCommand(string Ticker, SaveVerdictBody Body) : IRequest<ApiResponse>;
