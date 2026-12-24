namespace Meezan.Domain.Services.Budget;

/// <param name="Income">Of the running period, with what was carried over.</param>
/// <param name="EmergencyDue">Still to move to the emergency fund.</param>
public sealed record DivideMoneyInput(decimal Income, decimal InHand, decimal Reserved, decimal EmergencyDue);
