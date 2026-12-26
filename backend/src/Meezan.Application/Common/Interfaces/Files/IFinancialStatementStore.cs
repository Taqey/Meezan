using Meezan.Application.Features.Statements.Common.Dtos;

namespace Meezan.Application.Common.Interfaces.Files;

/// <summary>Stores uploaded financial statement files (PDF/Excel) and their MongoDB metadata for the upcoming AI extraction pipeline.</summary>
public interface IFinancialStatementStore
{
    Task<IReadOnlyList<FinancialStatementDto>> ListAsync(
        string? ticker,
        int? year,
        string? quarter,
        string? statementType,
        CancellationToken cancellationToken = default);

    Task<FinancialStatementDto> SaveAsync(
        string ticker,
        int year,
        string quarter,
        string statementType,
        string fileName,
        string contentType,
        Stream content,
        string? uploadedBy,
        DateTime uploadedAt,
        CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

    Task<FinancialStatementFileDto?> OpenReadAsync(string id, CancellationToken cancellationToken = default);
}
