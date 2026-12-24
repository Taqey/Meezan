using Meezan.Application.Features.Shariah.Queries.GetAdminShariah;

namespace Meezan.Application.Common.Interfaces.ReadServices;

public interface IShariahAdminReadService
{
    /// <summary>Null when there is no such stock; unknown when it has no verdict yet.</summary>
    Task<AdminShariahDto?> GetAsync(string ticker, CancellationToken cancellationToken = default);
}
