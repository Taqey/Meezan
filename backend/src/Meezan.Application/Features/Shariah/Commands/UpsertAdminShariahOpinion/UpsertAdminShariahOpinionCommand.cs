using MediatR;
using Meezan.Application.Common.Interfaces.Admin;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Shariah.Commands.UpsertAdminShariahOpinion;

public sealed record UpsertAdminShariahOpinionCommand(
    string Ticker,
    string SourceKey,
    string? Status,
    decimal? Percentage,
    string? Note) : IRequest<ApiResponse<AdminShariahOpinionItem>>;
