using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Funds.Classification.Dtos;

namespace Meezan.Application.Features.Funds.Classification.Queries.GetAdminClassificationTree;

public sealed record GetAdminClassificationTreeQuery(bool IncludeDeleted = false) : IRequest<ApiResponse<List<AdminClassificationNodeDto>>>;
