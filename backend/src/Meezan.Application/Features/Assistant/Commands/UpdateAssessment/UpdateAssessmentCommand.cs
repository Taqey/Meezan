using MediatR;
using Meezan.Application.Common.Behaviors;
using Meezan.Application.Common.Models;
using Meezan.Application.Features.Assistant.Common.Dtos;
using System.Text.Json;

namespace Meezan.Application.Features.Assistant.Commands.UpdateAssessment;

/// <summary>Adds the sent answers to the saved ones. Changing a finished round starts a new version and keeps the old one.</summary>
public sealed record UpdateAssessmentCommand(IReadOnlyDictionary<string, JsonElement> Answers) : IRequest<ApiResponse<AssessmentDto>>, IChangesUserData;
