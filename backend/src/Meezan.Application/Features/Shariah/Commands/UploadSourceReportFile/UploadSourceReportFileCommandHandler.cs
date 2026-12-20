using MediatR;
using Meezan.Application.Common.Interfaces.Storage;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.Features.Shariah.DTOs;

namespace Meezan.Application.Features.Shariah.Commands.UploadSourceReportFile;

public sealed class UploadSourceReportFileCommandHandler : IRequestHandler<UploadSourceReportFileCommand, ApiResponse<UploadSourceReportFileResultDto>>
{
    private readonly IShariahSourcePdfStorage _storage;

    public UploadSourceReportFileCommandHandler(IShariahSourcePdfStorage storage)
    {
        _storage = storage;
    }

    public async Task<ApiResponse<UploadSourceReportFileResultDto>> Handle(UploadSourceReportFileCommand request, CancellationToken cancellationToken)
    {
        var res = await _storage.SaveSourceReportFileAsync(
            request.SourceKey,
            request.FileStream,
            request.FileName,
            request.ContentType,
            request.Length,
            request.ReportDate,
            cancellationToken);
        return res.IsSuccess
            ? ApiResponse<UploadSourceReportFileResultDto>.Success(res.Value)
            : ApiResponse<UploadSourceReportFileResultDto>.Failure(res.Error.Message, res.Error.Type);
    }
}
