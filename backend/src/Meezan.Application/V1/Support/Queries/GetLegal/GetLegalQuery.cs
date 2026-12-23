using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;
using Meezan.Domain.App;

namespace Meezan.Application.V1.Support.Queries.GetLegal;

public sealed record GetLegalQuery(LegalKind Kind) : IRequest<ApiResponse<LegalDocumentDto>>;
