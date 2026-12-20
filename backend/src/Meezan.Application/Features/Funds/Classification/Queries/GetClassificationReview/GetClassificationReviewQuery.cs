using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Classification.Queries.GetClassificationReview;

public sealed record GetClassificationReviewQuery : IRequest<ApiResponse<ClassificationReviewDto>>;
