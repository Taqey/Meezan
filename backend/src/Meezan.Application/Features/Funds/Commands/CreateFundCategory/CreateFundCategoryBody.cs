namespace Meezan.Application.Features.Funds.Commands.CreateFundCategory;

public sealed record CreateFundCategoryBody(string Slug, string NameAr, string NameEn, int SortOrder, string? Parent = null, string? NoteAr = null, string? NoteEn = null);
