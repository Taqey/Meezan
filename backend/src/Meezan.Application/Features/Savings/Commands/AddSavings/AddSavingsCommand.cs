using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Savings.Common.Dtos;

namespace Meezan.Application.Features.Savings.Commands.AddSavings;

public sealed record AddSavingsCommand(SavingsBody Body) : IRequest<ApiResponse<IdDto>>, IChangesUserData;
