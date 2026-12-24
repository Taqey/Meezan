using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Commitments.Commands.PayCommitment;

/// <summary>Marks this month's payment. Doing it twice in the same month changes nothing.</summary>
/// <param name="Amount">Credit cards only: what was really paid.</param>
public sealed record PayCommitmentCommand(long Id, decimal? Amount = null) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
