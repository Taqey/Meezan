using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Savings.Common.Dtos;

namespace Meezan.Application.Features.Savings.Commands.UpdateSavings;

public sealed record UpdateSavingsCommand(long Id, SavingsBody Body) : IRequest<ApiResponse<IdDto>>, IChangesUserData;
