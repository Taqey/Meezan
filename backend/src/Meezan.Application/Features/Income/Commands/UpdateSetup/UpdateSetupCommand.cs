using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Income.Common.Dtos;

namespace Meezan.Application.Features.Income.Commands.UpdateSetup;

public sealed record UpdateSetupCommand(MoneySetupBody Body) : IRequest<ApiResponse<MoneySetupDto>>, IChangesUserData;
