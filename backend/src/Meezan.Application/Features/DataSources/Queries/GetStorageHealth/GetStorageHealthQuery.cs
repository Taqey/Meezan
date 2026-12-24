using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.DataSources.Queries.GetStorageHealth;

public sealed record GetStorageHealthQuery : IRequest<ApiResponse<StorageHealthDto>>;
