using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Jobs.Queries.GetHealth;

public sealed record GetHealthQuery : IRequest<ApiResponse<StorageHealthDto>>;
