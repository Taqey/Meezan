using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Common.Behaviors;
using Meezan.Application.V1.Contracts.Assistant;
using System.Text.Json;

namespace Meezan.Application.V1.Assistant.Commands.UpdateAssessment;

/// <summary>Adds the sent answers to the saved ones. Changing a finished round starts a new version and keeps the old one.</summary>
public sealed record UpdateAssessmentCommand(IReadOnlyDictionary<string, JsonElement> Answers) : IRequest<ApiResponse<AssessmentDto>>, IChangesUserData;
