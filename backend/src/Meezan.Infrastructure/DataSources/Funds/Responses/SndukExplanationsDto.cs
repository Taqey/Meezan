namespace Meezan.Infrastructure.DataSources.Funds.Responses;

public sealed class SndukExplanationsDto
{
    public SndukExplanationDto? Performance { get; set; }
    public SndukExplanationDto? Risk { get; set; }
    public SndukExplanationDto? Cost { get; set; }
    public SndukExplanationDto? Stability { get; set; }
    public SndukExplanationDto? Diversification { get; set; }
}
