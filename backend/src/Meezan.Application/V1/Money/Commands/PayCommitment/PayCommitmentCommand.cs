using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.PayCommitment;

/// <summary>Marks this month's payment. Doing it twice in the same month changes nothing.</summary>
public sealed record PayCommitmentCommand(long Id) : IRequest<ApiResponse<MoneyWriteResultDto>>, IChangesUserData;
