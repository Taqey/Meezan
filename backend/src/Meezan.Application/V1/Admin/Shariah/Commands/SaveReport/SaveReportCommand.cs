using MediatR;
using Meezan.Application.Common.Models.Response;

namespace Meezan.Application.V1.Admin.Shariah.Commands.SaveReport;

public sealed record SaveReportCommand(string Source, Stream File) : IRequest<ApiResponse>;
