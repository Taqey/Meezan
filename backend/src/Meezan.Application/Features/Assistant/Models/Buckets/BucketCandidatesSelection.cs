using Meezan.Application.Features.Funds.Listing.Dtos;

namespace Meezan.Application.Features.Assistant.Models.Buckets;

public sealed record BucketCandidatesSelection(
    List<FundListItemDto> Candidates,
    string ReasonAr);
