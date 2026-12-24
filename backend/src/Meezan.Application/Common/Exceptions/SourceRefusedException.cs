namespace Meezan.Application.Common.Exceptions;

/// <summary>The site does not want to be asked now. Whoever asks stops at once and tries nothing else.</summary>
public sealed class SourceRefusedException(string message) : Exception(message);
