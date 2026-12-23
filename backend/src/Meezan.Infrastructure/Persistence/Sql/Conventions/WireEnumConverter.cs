using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace Meezan.Infrastructure.Persistence.Sql.Conventions;

internal sealed class WireEnumConverter<TEnum>() : ValueConverter<TEnum, string>(
    value => WireEnums.ToText(value),
    text => WireEnums.Parse<TEnum>(text))
    where TEnum : struct, Enum;
