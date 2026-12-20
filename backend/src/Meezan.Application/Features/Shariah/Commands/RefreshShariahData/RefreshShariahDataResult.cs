namespace Meezan.Application.Features.Shariah.Commands.RefreshShariahData;

public record RefreshShariahDataResult(
    bool Success,
    string? Message,
    int PctUpdatedCount,
    int SkippedNoValueCount,
    int SkippedNotFoundCount,
    int StocksFullyRefreshedCount);
