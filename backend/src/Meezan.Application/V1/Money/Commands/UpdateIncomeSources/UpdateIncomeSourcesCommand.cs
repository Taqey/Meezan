using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.UpdateIncomeSources;

/// <summary>The whole list: a kind that is not in it is removed.</summary>
public sealed record UpdateIncomeSourcesCommand(IReadOnlyList<IncomeSourceDto> Sources) : IRequest<ApiResponse<IReadOnlyList<IncomeSourceDto>>>, IChangesUserData;
