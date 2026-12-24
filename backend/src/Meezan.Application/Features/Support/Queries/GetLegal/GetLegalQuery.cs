using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Domain.App;

namespace Meezan.Application.Features.Support.Queries.GetLegal;

public sealed record GetLegalQuery(LegalKind Kind) : IRequest<ApiResponse<LegalDocumentDto>>;
