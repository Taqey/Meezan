using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Statements.Commands.DeleteFinancialStatement;

public sealed record DeleteFinancialStatementCommand(string Id) : IRequest<ApiResponse>;
