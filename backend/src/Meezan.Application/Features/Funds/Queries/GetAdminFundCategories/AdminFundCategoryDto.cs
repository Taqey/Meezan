namespace Meezan.Application.Features.Funds.Queries.GetAdminFundCategories;

/// <param name="Funds">Sitting on this category itself, not below it.</param>
public sealed record AdminFundCategoryDto(string Slug, string NameAr, string NameEn, int SortOrder, int Funds, int ManualFunds, string? Parent = null, string? NoteAr = null, string? NoteEn = null);
