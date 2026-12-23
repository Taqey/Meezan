namespace Meezan.Seed;

/// <summary>Counts for the summary, and everything refused or corrected with its reason.</summary>
public sealed class SeedLog
{
    private readonly List<string> _rejected = [];

    public Dictionary<string, int> Counts { get; } = [];
    public IReadOnlyList<string> Rejected => _rejected;

    public void Count(string name, int value)
    {
        Counts[name] = value;
        Console.WriteLine($"  {name,-24} {value,8}");
    }

    public void Reject(string reason) => _rejected.Add(reason);
}
