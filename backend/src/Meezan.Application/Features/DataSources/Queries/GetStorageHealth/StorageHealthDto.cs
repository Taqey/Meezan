namespace Meezan.Application.Features.DataSources.Queries.GetStorageHealth;

/// <param name="Redis">Missing when the server runs without Redis.</param>
/// <param name="OutboxWaiting">Messages older than a minute that are not handled yet.</param>
public sealed record StorageHealthDto(bool Sql, bool Mongo, bool? Redis, int? OutboxWaiting);
