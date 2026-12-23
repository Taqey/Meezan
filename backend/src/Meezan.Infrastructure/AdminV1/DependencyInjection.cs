using Meezan.Application.Common.Interfaces.Integrations;
using Meezan.Application.V1.Admin.Indices.Interfaces;
using Meezan.Application.V1.Admin.Shariah.Interfaces;
using Meezan.Infrastructure.AdminV1.Files;
using Meezan.Infrastructure.Integrations.Excel;
using Microsoft.Extensions.DependencyInjection;

namespace Meezan.Infrastructure.AdminV1;

public static class DependencyInjection
{
    /// <summary>Files, sources and jobs behind /api/v1/admin.</summary>
    public static IServiceCollection AddAdminV1(this IServiceCollection services, string filesFolder) => services
        .AddSingleton<IExcelParserService, ExcelParserService>()
        .AddSingleton<IIndexFileReader, IndexFileReader>()
        .AddSingleton<IReportFiles>(new ReportFiles(Path.Combine(filesFolder, "shariah")));
}
