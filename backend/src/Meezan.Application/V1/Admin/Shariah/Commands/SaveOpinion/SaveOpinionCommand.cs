using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.Commands.SaveOpinion;

public sealed record SaveOpinionCommand(string Ticker, string Source, SaveOpinionBody Body) : IRequest<ApiResponse>;
