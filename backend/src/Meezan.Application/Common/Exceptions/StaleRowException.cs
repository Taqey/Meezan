namespace Meezan.Application.Common.Exceptions;

public sealed class StaleRowException(string message, Exception? inner = null) : Exception(message, inner);
