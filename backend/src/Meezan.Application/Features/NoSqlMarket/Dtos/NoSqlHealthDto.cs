using Meezan.Application.Common.Interfaces.NoSql;

namespace Meezan.Application.Features.NoSqlMarket.Dtos;

public sealed record NoSqlHealthDto(
    string L1OutputCache,
    NoSqlL2CacheStatusDto L2Cache,
    NoSqlHealthStatus L3MongoDb,
    string L4SqlServer);
