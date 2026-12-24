namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class SndukCompetingResponse
{
    public SndukFundDto[] Funds { get; set; } = [];
    public SndukCompetingResult[]? Result { get; set; }
}
