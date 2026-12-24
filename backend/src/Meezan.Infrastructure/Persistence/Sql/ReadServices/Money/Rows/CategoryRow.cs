using Meezan.Application.Features.Expenses.Queries.GetCategories;
using System.Text.Json;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Money.Rows;

internal sealed class CategoryRow
{
    public int Id { get; init; }
    public int? ParentId { get; init; }
    public string Slug { get; init; } = string.Empty;
    public string Name { get; init; } = string.Empty;
    public bool IsEssential { get; init; }
    public string? Keywords { get; init; }

    public CategoryDto ToDto()
    {
        var keywords = Keywords is null ? null : JsonSerializer.Deserialize<List<string>>(Keywords);
        return new(Id, Slug, Name, IsEssential, ParentId, keywords is { Count: > 0 } ? keywords : null);
    }
}
