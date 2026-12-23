using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.UpdateSetup;

public sealed record UpdateSetupCommand(MoneySetupBody Body) : IRequest<ApiResponse<MoneySetupDto>>, IChangesUserData;
