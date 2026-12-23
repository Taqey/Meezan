using MediatR;
using Meezan.Application.Common.Models.Response;
using Meezan.Application.V1.Contracts.Account;

namespace Meezan.Application.V1.Support.Commands.RegisterDevice;

/// <summary>One phone, one row: when someone else signs in on it, the token moves to them.</summary>
public sealed record RegisterDeviceCommand(DeviceBody Body) : IRequest<ApiResponse>;
