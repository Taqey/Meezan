using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Dashboard.Commands.CloseMonth;

/// <summary>Moves what is left and not reserved to savings. The month itself goes on until the next income.</summary>
public sealed record CloseMonthCommand : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
