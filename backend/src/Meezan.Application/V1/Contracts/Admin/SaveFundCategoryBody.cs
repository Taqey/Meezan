namespace Meezan.Application.V1.Contracts.Admin;

public sealed record SaveFundCategoryBody(string NameAr, string NameEn, int SortOrder, string? Parent = null, string? NoteAr = null, string? NoteEn = null);
