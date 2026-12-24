namespace Meezan.Application.Features.Auth.Common.Models;

/// <summary>Result of checking a password or a code. Wrong ones count towards the lockout.</summary>
public enum SecretCheck { Valid, Wrong, LockedOut }
