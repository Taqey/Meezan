using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.Cover;

/// <summary>Covers an overspend from savings, from what was set aside, or by borrowing. A movement, never income.</summary>
public sealed record CoverCommand(CoverBody Body) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
