using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.Features.Funds.Classification.Queries.GetClassificationDeletePreview;

public sealed record GetClassificationDeletePreviewQuery(int Id) : IRequest<ApiResponse<ClassificationDeletePreviewDto>>;
