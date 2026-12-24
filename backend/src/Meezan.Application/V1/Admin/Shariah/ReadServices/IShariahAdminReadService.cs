using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Shariah.ReadServices;

public interface IShariahAdminReadService
{
    /// <summary>Null when there is no such stock; unknown when it has no verdict yet.</summary>
    Task<AdminShariahDto?> GetAsync(string ticker, CancellationToken cancellationToken = default);
}
