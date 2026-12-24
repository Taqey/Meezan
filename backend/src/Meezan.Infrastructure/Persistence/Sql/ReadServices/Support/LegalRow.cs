namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Support;

internal sealed class LegalRow
{
    public int Version { get; init; }
    public string Sections { get; init; } = "[]";
}
