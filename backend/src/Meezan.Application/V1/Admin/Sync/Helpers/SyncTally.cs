using Meezan.Application.Common.Interfaces.Persistence.V1;
using Meezan.Application.V1.Admin.Common;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Sync.Helpers;

/// <summary>Collects the result of one refresh.</summary>
public sealed class SyncTally(string source, DateTime startedAt)
{
    private readonly List<string> _notes = [];
    private int _skipped;

    public List<string> Updated { get; } = [];

    public void Skip(string note)
    {
        _skipped++;
        _notes.Add(note);
    }

    public void Note(string note) => _notes.Add(note);

    public SyncResultDto ToResult() => new(Updated.Count, _skipped, [.. _notes.Take(AdminRules.MaxTickers)]);

    /// <param name="succeeded">Said out loud when "nothing to do" is also a good result.</param>
    public SyncRunRecorded ToRun(DateTime finishedAt, bool? succeeded = null) => new(source, startedAt, finishedAt, succeeded ?? Updated.Count > 0, Updated.Count, _skipped, _notes);
}
