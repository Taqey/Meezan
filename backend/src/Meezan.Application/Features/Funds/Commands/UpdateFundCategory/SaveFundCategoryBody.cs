namespace Meezan.Application.Features.Funds.Commands.UpdateFundCategory;

public sealed record SaveFundCategoryBody(string NameAr, string NameEn, int SortOrder, string? Parent = null, string? NoteAr = null, string? NoteEn = null);
