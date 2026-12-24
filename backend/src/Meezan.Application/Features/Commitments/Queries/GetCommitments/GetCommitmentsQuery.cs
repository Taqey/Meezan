using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Commitments.Common.Dtos;

namespace Meezan.Application.Features.Commitments.Queries.GetCommitments;

public sealed record GetCommitmentsQuery : IRequest<ApiResponse<CommitmentsDto>>;
