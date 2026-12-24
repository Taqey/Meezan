using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Common.Interfaces.Jobs;

public interface IJobRunner
{
    /// <summary>False in Local: nothing there may call the real sources.</summary>
    bool IsOn { get; }

    bool IsRunning(string name);

    /// <summary>Starts it in the background, after the jobs before it. False when it is already running or waiting.</summary>
    bool TryStart(JobDefinition job);
}
