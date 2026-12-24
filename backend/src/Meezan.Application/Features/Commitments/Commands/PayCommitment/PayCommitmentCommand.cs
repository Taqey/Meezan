using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Commitments.Commands.PayCommitment;

/// <summary>Marks this month's payment. Doing it twice in the same month changes nothing.</summary>
public sealed record PayCommitmentCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
