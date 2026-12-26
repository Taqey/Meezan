using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Statements.Common.Dtos;

namespace Meezan.Application.Features.Statements.Queries.GetFinancialStatements;

public sealed record GetFinancialStatementsQuery(
    string? Ticker = null,
    int? Year = null,
    string? Quarter = null,
    string? StatementType = null) : IRequest<ApiResponse<IReadOnlyList<FinancialStatementDto>>>;
