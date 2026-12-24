using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Savings.Common.Dtos;

namespace Meezan.Application.Features.Savings.Queries.GetSavings;

public sealed record GetSavingsQuery : IRequest<ApiResponse<IReadOnlyList<SavingsDto>>>;
