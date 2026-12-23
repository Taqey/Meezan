using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Admin;

namespace Meezan.Application.V1.Admin.Indices.Commands.ImportMembers;

/// <summary>The file replaces the whole membership of the index.</summary>
public sealed record ImportIndexMembersCommand(string Code, Stream File, string FileName) : IRequest<ApiResponse<IndexImportDto>>;
