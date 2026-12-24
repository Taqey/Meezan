using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Shariah.Commands.SaveReport;

public sealed record SaveReportCommand(string Source, Stream File) : IRequest<ApiResponse>;
