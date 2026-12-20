using MediatR;
using Meezan.Application.Common.Interfaces.Caching;
using Meezan.Application.Common.Interfaces.Persistence;
using Meezan.Application.Common.Models.Response;
using Meezan.Domain.Models;

namespace Meezan.Application.Features.Funds.Classification.Commands.SeedMigrateClassification;

public sealed record SeedMigrateClassificationCommand : IRequest<ApiResponse<ClassificationMigrationReport>>, ITransactionalCommand, IInvalidatesFundCatalog;
