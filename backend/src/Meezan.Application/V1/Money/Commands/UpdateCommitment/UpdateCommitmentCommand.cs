using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Common;
using Meezan.Application.V1.Contracts.Money;

namespace Meezan.Application.V1.Money.Commands.UpdateCommitment;

public sealed record UpdateCommitmentCommand(long Id, CommitmentBody Body) : IRequest<ApiResponse<IdDto>>, IChangesUserData;
