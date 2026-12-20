namespace Meezan.Application.Features.Auth.Dtos;

public sealed record AuthActionResult<T>(
    bool IsSuccess,
    int StatusCode,
    T? Data,
    string? ErrorMessage);
