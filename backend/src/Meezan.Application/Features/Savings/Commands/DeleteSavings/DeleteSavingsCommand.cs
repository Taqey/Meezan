using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Savings.Commands.DeleteSavings;

public sealed record DeleteSavingsCommand(long Id) : IRequest<ApiResponse>, IChangesUserData;
