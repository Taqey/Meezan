namespace Meezan.Domain.Services.Assistant;

public static class RealReturn
{
    /// <summary>Fisher: what is left of a yearly return after inflation. All in percent.</summary>
    public static double Calculate(double nominal, double inflation) => ((1 + nominal / 100) / (1 + inflation / 100) - 1) * 100;
}
