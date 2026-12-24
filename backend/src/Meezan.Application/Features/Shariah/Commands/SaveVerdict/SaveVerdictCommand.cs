using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Shariah.Common.Dtos;

namespace Meezan.Application.Features.Shariah.Commands.SaveVerdict;

public sealed record SaveVerdictCommand(string Ticker, SaveVerdictBody Body) : IRequest<ApiResponse>;
