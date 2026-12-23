using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Meezan.Infrastructure.Persistence.Sql.Conventions;

/// <summary>datetime2 has no time zone; everything stored is UTC and is read back as UTC.</summary>
internal sealed class UtcDateTimeConverter() : ValueConverter<DateTime, DateTime>(
    value => value.Kind == DateTimeKind.Local ? value.ToUniversalTime() : value,
    value => DateTime.SpecifyKind(value, DateTimeKind.Utc));
