namespace Meezan.Domain.Services.DecisionTools;

/// <param name="Difference">Positive when the gam'eya is better.</param>
public sealed record GameyaOrSaveResult(double Pot, double GameyaEnd, double AloneEnd, double Difference);
