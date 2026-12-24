namespace Meezan.Migrate.Old;

public sealed record OldFund(int Id, string Code, string Slug, string DisplayName, bool IsNameManuallyEdited);
