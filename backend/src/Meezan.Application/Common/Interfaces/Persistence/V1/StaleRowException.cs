namespace Meezan.Application.Common.Interfaces.Persistence.V1;

public sealed class StaleRowException(string message, Exception inner) : Exception(message, inner);
