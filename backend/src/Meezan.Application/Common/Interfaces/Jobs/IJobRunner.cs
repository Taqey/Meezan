using Meezan.Application.Features.DataSources.Common.Helpers;

namespace Meezan.Application.Common.Interfaces.Jobs;

public interface IJobRunner
{
    /// <summary>False in Local: nothing there may call the real sources.</summary>
    bool IsOn { get; }

    bool IsRunning(string name);

    /// <summary>Starts it in the background. False when it is already running.</summary>
    bool TryStart(JobDefinition job);
}
