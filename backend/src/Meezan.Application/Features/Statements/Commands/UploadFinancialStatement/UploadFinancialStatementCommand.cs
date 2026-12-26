using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Statements.Common.Dtos;

namespace Meezan.Application.Features.Statements.Commands.UploadFinancialStatement;

public sealed record UploadFinancialStatementCommand(
    string Ticker,
    int Year,
    string Quarter,
    string StatementType,
    string FileName,
    string ContentType,
    long FileLength,
    Stream Content) : IRequest<ApiResponse<FinancialStatementDto>>;
