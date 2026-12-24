using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Savings.Common.Dtos;

namespace Meezan.Application.Features.Savings.Commands.Cover;

/// <summary>Covers an overspend from savings, from what was set aside, or by borrowing. A movement, never income.</summary>
public sealed record CoverCommand(CoverBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
