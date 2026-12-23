namespace Meezan.Domain.Money.Rules.Tools;

/// <param name="Difference">Positive when the gam'eya is better.</param>
public sealed record GameyaOrSaveResult(double Pot, double GameyaEnd, double AloneEnd, double Difference);
