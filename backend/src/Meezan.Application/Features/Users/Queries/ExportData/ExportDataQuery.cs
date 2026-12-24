using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Users.Common.Helpers;

namespace Meezan.Application.Features.Users.Queries.ExportData;

/// <summary>The user's own data as one CSV file.</summary>
public sealed record ExportDataQuery(IReadOnlyList<ExportPart> Parts) : IRequest<ApiResponse<byte[]>>;
