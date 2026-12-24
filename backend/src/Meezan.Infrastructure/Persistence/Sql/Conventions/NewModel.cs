using Meezan.Infrastructure.OldSchema;

namespace Meezan.Infrastructure.Persistence.Sql.Conventions;

/// <summary>
/// Asked for by every configuration of the new schema. The old ApplicationDbContext applies all configurations
/// it can create without arguments, so this keeps the new tables out of the old model.
/// </summary>
internal sealed class NewModel;
