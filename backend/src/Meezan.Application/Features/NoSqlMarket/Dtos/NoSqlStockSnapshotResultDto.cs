using Meezan.Application.Common.Interfaces.NoSql;

namespace Meezan.Application.Features.NoSqlMarket.Dtos;

public sealed record NoSqlStockSnapshotResultDto(
    string Source,
    NoSqlStockSnapshot Snapshot);
