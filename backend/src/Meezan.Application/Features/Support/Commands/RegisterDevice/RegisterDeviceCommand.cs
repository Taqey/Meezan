using MediatR;
using Meezan.Application.Common.Models;

namespace Meezan.Application.Features.Support.Commands.RegisterDevice;

/// <summary>One phone, one row: when someone else signs in on it, the token moves to them.</summary>
public sealed record RegisterDeviceCommand(DeviceBody Body) : IRequest<ApiResponse>;
