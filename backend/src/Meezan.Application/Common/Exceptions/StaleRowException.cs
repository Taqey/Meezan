namespace Meezan.Application.Common.Exceptions;

public sealed class StaleRowException(string message, Exception inner) : Exception(message, inner);
