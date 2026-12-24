using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Shariah.Commands.SaveOpinion;

public sealed record SaveOpinionCommand(string Ticker, string Source, SaveOpinionBody Body) : IRequest<ApiResponse>;
