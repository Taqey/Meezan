using Meezan.Application.Features.Funds.Queries.GetAdminFundCategories;

namespace Meezan.Infrastructure.Persistence.Sql.ReadServices.Admin.Funds;

internal sealed class AdminFundCategoryRow
{
    public string Slug { get; init; } = string.Empty;
    public string? Parent { get; init; }
    public string NameAr { get; init; } = string.Empty;
    public string NameEn { get; init; } = string.Empty;
    public string? NoteAr { get; init; }
    public string? NoteEn { get; init; }
    public int SortOrder { get; init; }
    public int Funds { get; init; }
    public int ManualFunds { get; init; }

    public AdminFundCategoryDto ToDto() => new(Slug, NameAr, NameEn, SortOrder, Funds, ManualFunds, Parent, NoteAr, NoteEn);
}
