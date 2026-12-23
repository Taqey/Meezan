using Meezan.Domain.App;

namespace Meezan.Application.V1.Contracts.Account;

public sealed record DeviceBody(string Token, DevicePlatform Platform);
