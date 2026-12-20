using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Scraping.Commands.RunCombinedScrape;

public record RunCombinedScrapeCommand(
    string TriggeredBy = "Manual",
    ScrapeDataBucket Bucket = ScrapeDataBucket.LiveDaily)
    : IRequest<ApiResponse<RunCombinedScrapeResult>>, IInvalidatesMarketCache;
