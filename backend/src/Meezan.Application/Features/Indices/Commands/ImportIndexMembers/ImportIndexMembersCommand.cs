using MediatR;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Indices.Common.Dtos;

namespace Meezan.Application.Features.Indices.Commands.ImportIndexMembers;

/// <summary>The file replaces the whole membership of the index.</summary>
public sealed record ImportIndexMembersCommand(string Code, Stream File, string FileName) : IRequest<ApiResponse<IndexImportDto>>;
