using Meezan.Domain.App;

namespace Meezan.Application.Features.Support.Commands.RegisterDevice;

public sealed record DeviceBody(string Token, DevicePlatform Platform);
