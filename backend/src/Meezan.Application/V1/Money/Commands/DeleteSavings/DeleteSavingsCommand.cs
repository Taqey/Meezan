using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;

namespace Meezan.Application.V1.Money.Commands.DeleteSavings;

public sealed record DeleteSavingsCommand(long Id) : IRequest<ApiResponse>, IChangesUserData;
