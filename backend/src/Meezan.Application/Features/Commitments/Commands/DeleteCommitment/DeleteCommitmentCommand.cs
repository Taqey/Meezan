using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Commitments.Commands.DeleteCommitment;

/// <summary>What was already paid stays in its months.</summary>
public sealed record DeleteCommitmentCommand(long Id) : IRequest<ApiResponse>, IChangesUserData;
