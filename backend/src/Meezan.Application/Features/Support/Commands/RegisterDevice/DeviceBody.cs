using Meezan.Domain.Enums.Users;

namespace Meezan.Application.Features.Support.Commands.RegisterDevice;

public sealed record DeviceBody(string Token, DevicePlatform Platform);
