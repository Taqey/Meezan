namespace Meezan.Application.V1.Auth.Interfaces;

/// <summary>Result of checking a password or a code. Wrong ones count towards the lockout.</summary>
public enum SecretCheck { Valid, Wrong, LockedOut }
