namespace Meezan.Migrate.Old;

/// <param name="Action">1 include, 2 exclude, 3 back to automatic.</param>
public sealed record OldFundClass(int Id, string Code, string Slug, int Action, string CreatedBy);
