namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class SndukFundListResponse
{
    public SndukFundDto[] Funds { get; set; } = [];
    public SndukFundResult[]? Result { get; set; }
}
