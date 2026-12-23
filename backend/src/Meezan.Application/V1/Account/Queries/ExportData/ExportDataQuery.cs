using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Account.Helpers;

namespace Meezan.Application.V1.Account.Queries.ExportData;

/// <summary>The user's own data as one CSV file.</summary>
public sealed record ExportDataQuery(IReadOnlyList<ExportPart> Parts) : IRequest<ApiResponse<byte[]>>;
