using Meezan.Domain.Entities.Money;

namespace Meezan.Domain.Services.DecisionTools;

public sealed record GameyaOrSaveInput(double Payment, int Months, int Turn, double ReturnPercent);
