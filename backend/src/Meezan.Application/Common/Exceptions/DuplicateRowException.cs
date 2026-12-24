namespace Meezan.Application.Common.Exceptions;

public sealed class DuplicateRowException(string message, Exception inner) : Exception(message, inner);
