namespace Meezan.Domain.Constants;

/// <summary>Keys of the sources we trust. One of them saying compliant is enough.</summary>
public static class ShariahSources
{
    public const string HalalBourse = "HalalBourse";
    public const string Musaffa = "Musaffa";
    public const string Kashif = "Kashif";
    public const string HalalInvest = "HalalInvest";
    public const string Thndr = "Thndr";
    public const string FaisalBank = "FaisalBank";
    public const string Ostoul = "Ostoul";
    public const string AlRajhi = "AlRajhi";
    public const string Yaqeen = "Yaqeen";

    public static IReadOnlyList<string> All { get; } = [HalalBourse, Musaffa, Kashif, HalalInvest, Thndr, FaisalBank, Ostoul, AlRajhi, Yaqeen];

    /// <summary>These publish a PDF list that a person enters; the feed never writes them.</summary>
    public static IReadOnlyList<string> WithReports { get; } = [FaisalBank, Ostoul];
}
