using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Income.Common.Dtos;

namespace Meezan.Application.Features.Income.Commands.UpdateIncomeSources;

/// <summary>The whole list: a kind that is not in it is removed.</summary>
public sealed record UpdateIncomeSourcesCommand(IReadOnlyList<IncomeSourceDto> Sources) : IRequest<ApiResponse<IReadOnlyList<IncomeSourceDto>>>, IChangesUserData;
