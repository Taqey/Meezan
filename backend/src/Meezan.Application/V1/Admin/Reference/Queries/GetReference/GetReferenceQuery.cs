using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Reference.Queries.GetReference;

public sealed record GetReferenceQuery : IRequest<ApiResponse<AdminReferenceDto>>;
