namespace Meezan.Application.Features.Statements.Common.Dtos;

public sealed record FinancialStatementFileDto(Stream Content, string ContentType, string FileName);
