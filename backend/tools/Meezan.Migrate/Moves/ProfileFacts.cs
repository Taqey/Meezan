using System.Text.Json;

namespace Meezan.Migrate.Moves;

/// <param name="Answers">Investing answers under the app's keys; only those with an exact match.</param>
internal sealed record ProfileFacts(decimal? Essentials, decimal? Cash, Dictionary<string, JsonElement> Answers);
