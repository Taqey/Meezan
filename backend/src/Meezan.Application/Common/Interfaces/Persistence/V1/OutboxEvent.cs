namespace Meezan.Application.Common.Interfaces.Persistence.V1;

/// <summary>Something to do after a save. Handling the same event twice must give the same result.</summary>
public abstract record OutboxEvent;
