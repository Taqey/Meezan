using Meezan.Application.Common.Interfaces.Repositories.Stocks;
using Meezan.Application.Common.Models.Stocks;
using Meezan.Domain.Entities;

namespace Meezan.Application.Features.Indices.Commands.UploadIndexFile.Helpers;

public static class IndexSectorResolver
{
    public static async Task<(Dictionary<string, Sector> SectorMap, int SectorsAdded)> ResolveAndPersistSectorsAsync(
        IStockRepository stockRepository,
        IEnumerable<ParsedConstituentDto> parsedConstituents,
        CancellationToken cancellationToken)
    {
        var sectorMap = new Dictionary<string, Sector>(StringComparer.OrdinalIgnoreCase);
        int sectorsAdded = 0;

        foreach (var item in parsedConstituents)
        {
            var cleanAr = item.SectorAr?.Trim();
            var cleanEn = item.SectorEn?.Trim();
            if (string.IsNullOrWhiteSpace(cleanAr) && string.IsNullOrWhiteSpace(cleanEn))
                continue;

            var key = !string.IsNullOrEmpty(cleanEn) ? cleanEn : cleanAr!;
            if (!sectorMap.ContainsKey(key))
            {
                var (sec, isNew) = await stockRepository.GetOrCreateSectorWithFlagAsync(cleanAr, cleanEn, cancellationToken);
                if (sec != null)
                {
                    sectorMap[key] = sec;
                    if (!string.IsNullOrEmpty(cleanAr) && !sectorMap.ContainsKey(cleanAr))
                        sectorMap[cleanAr] = sec;
                    if (!string.IsNullOrEmpty(cleanEn) && !sectorMap.ContainsKey(cleanEn))
                        sectorMap[cleanEn] = sec;

                    if (isNew)
                    {
                        sectorsAdded++;
                    }
                }
            }
        }

        return (sectorMap, sectorsAdded);
    }

    public static Sector? FindSector(
        Dictionary<string, Sector> sectorMap,
        string? sectorEn,
        string? sectorAr)
    {
        var cleanSecEn = sectorEn?.Trim();
        var cleanSecAr = sectorAr?.Trim();

        if (!string.IsNullOrEmpty(cleanSecEn) && sectorMap.TryGetValue(cleanSecEn, out var sByEn))
            return sByEn;

        if (!string.IsNullOrEmpty(cleanSecAr) && sectorMap.TryGetValue(cleanSecAr, out var sByAr))
            return sByAr;

        return null;
    }
}
