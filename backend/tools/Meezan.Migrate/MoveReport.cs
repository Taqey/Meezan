namespace Meezan.Migrate;

/// <summary>Counts and reasons. Users appear by id only; amounts, emails and setting values never do.</summary>
public sealed class MoveReport(bool written)
{
    private readonly SortedDictionary<string, int> _moved = [];
    private readonly List<string> _left = [];

    public bool Written { get; } = written;
    public IReadOnlyDictionary<string, int> Moved => _moved;

    /// <summary>What stays behind, and why.</summary>
    public IReadOnlyList<string> Left => _left;

    public void Count(string what, int by = 1) => _moved[what] = _moved.GetValueOrDefault(what) + by;

    public void Leave(string reason) => _left.Add(reason);

    public void Print(TextWriter output)
    {
        output.WriteLine(Written ? "Moved" : $"DRY RUN, nothing was written. Add {MigrateOptions.WriteFlag} to move");
        foreach (var (what, count) in _moved) output.WriteLine($"  {what,-28} {count,6}");
        output.WriteLine($"Left behind: {_left.Count}");
        foreach (var line in _left) output.WriteLine($"  {line}");
    }
}
