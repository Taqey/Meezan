using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;

namespace Meezan.Application.V1.Money.Commands.DeleteCommitment;

/// <summary>What was already paid stays in its months.</summary>
public sealed record DeleteCommitmentCommand(long Id) : IRequest<ApiResponse>, IChangesUserData;
