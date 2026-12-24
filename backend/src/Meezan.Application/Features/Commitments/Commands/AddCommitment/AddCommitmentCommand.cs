using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Commitments.Common.Dtos;

namespace Meezan.Application.Features.Commitments.Commands.AddCommitment;

public sealed record AddCommitmentCommand(CommitmentBody Body) : IRequest<ApiResponse<IdDto>>, IChangesUserData;
