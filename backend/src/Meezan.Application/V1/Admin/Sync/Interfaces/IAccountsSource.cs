namespace Meezan.Application.V1.Admin.Sync.Interfaces;

public interface IAccountsSource
{
    /// <summary>Null when the page is missing or has no numbers. It waits between pages, so many stocks take minutes.</summary>
    Task<SourceAccounts?> GetAsync(string ticker, CancellationToken cancellationToken = default);
}
