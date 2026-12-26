using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Statements.Common.Dtos;

namespace Meezan.Application.Features.Statements.Queries.DownloadFinancialStatement;

public sealed record DownloadFinancialStatementQuery(string Id) : IRequest<ApiResponse<FinancialStatementFileDto>>;
