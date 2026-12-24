namespace Meezan.Migrate.Moves;

internal sealed record OldQuestion(string Question, IReadOnlyList<string> Options, int CorrectIndex);
