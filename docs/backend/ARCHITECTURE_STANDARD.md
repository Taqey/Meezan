# Meezan Backend Architecture Standard (Clean Architecture + Pure CQRS / MediatR)

Authoritative blueprint for every new or refactored backend feature in **Meezan** (`backend/Meezan.slnx`).
Reference implementation: **`Features/Assistant/` (`RecommendFunds`)**.

---

## 1. Clean Architecture Layer Boundaries

Dependencies always point **inward**. Never invert a dependency.

| Layer | May Reference | Must NEVER Reference / Contain |
| :--- | :--- | :--- |
| **`Meezan.Domain`** | Zero external packages or projects | EF Core, Dapper, Redis, MongoDB, ASP.NET Core, MediatR, `HttpClient`, file I/O |
| **`Meezan.Application`** | `Meezan.Domain`, `MediatR`, `FluentValidation`, `Microsoft.Extensions.DependencyInjection.Abstractions`, `Microsoft.Extensions.Options` | `Meezan.Infrastructure`, `Meezan.WebApi`, EF Core, Dapper, Redis, MongoDB, `SqlClient`, `HttpClient`, `File.*` / direct disk I/O, concrete ReadServices |
| **`Meezan.Infrastructure`** | `Meezan.Application` (transitively `Domain`) | `Meezan.WebApi`, ASP.NET Core controllers |
| **`Meezan.WebApi`** | `Meezan.Application`, `Meezan.Infrastructure` *(for DI composition root in `Program.cs` only)* | `UserManager<ApplicationUser>`, `RoleManager`, `using Meezan.Infrastructure.*` inside controllers, repositories, `IUnitOfWork`, `IMarketCacheService`, `IMarketNoSqlStore`, EF Core types (`DbUpdateException`), `IOutputCacheStore` inside controllers |

---

## 2. Directory & Namespace Blueprint

Namespaces must match folder paths exactly.

### `Meezan.Application`
```text
backend/src/Meezan.Application/
├── Common/
│   ├── Behaviors/                         # Validation, Transaction, CacheInvalidation
│   ├── Interfaces/
│   │   ├── Caching/                       # IMarketCacheService, IMarketCacheInvalidator
│   │   ├── Integrations/                  # Scrapers, external APIs, email/SMS, PDF/Excel
│   │   ├── ReadServices/<Feature>/        # I<Name>ReadService (query-side abstractions)
│   │   ├── Repositories/<Feature>/        # I<Entity>Repository, IUnitOfWork
│   │   ├── Security/                      # ICurrentUser, IAuthService, ITwoFactorAppService
│   │   └── Storage/                       # IFileStorage / ILogoStorage / IPdfStorage
│   └── Models/
│       ├── Dto/
│       │   └── PaginationDto.cs           # PaginationDto<T>
│       └── Response/
│           ├── ApiResponse.cs             # ApiResponse (void commands)
│           └── ApiResponseOfT.cs          # ApiResponse<T> (single / paginated)
└── Features/<Feature>/
    ├── Commands/
    │   └── <ActionName>/
    │       ├── <ActionName>Command.cs
    │       ├── <ActionName>CommandHandler.cs
    │       ├── <ActionName>CommandValidator.cs
    │       └── Helpers/                   # Optional pure stateless helpers (zero I/O)
    ├── Queries/
    │   └── <QueryName>/
    │       ├── <QueryName>Query.cs
    │       ├── <QueryName>QueryHandler.cs
    │       └── Helpers/                   # Optional pure stateless helpers (zero I/O)
    ├── Dtos/                              # Strongly-typed DTO records/classes (1 type/file)
    ├── Enums/                             # Feature enums & parsers (1 type/file)
    └── Models/
        └── <DomainGroup>/                 # Related internal models grouped semantically
```

### `Meezan.Infrastructure`
```text
backend/src/Meezan.Infrastructure/
├── Extensions/
│   └── <Feature>ServiceCollectionExtensions.cs  # DI registration per feature/subsystem
├── Persistence/
│   ├── Configurations/                          # EF Core Fluent API configs
│   ├── ReadServices/<Feature>/                  # Implementations of I<Name>ReadService + I/O helpers
│   └── Repositories/<Feature>/                  # Implementations of I<Entity>Repository
├── Caching/                                     # HybridRedisCacheService, OutputCache hooks
├── Identity/                                    # Identity / JWT / OAuth / OTP / 2FA impls
├── Integrations/                                # Scrapers, Excel, Shariah PDF/API clients
└── NoSql/                                       # MongoDB store & documents
```

### `Meezan.WebApi`
```text
backend/src/Meezan.WebApi/
├── Contracts/
│   ├── Common/
│   │   ├── ApiHttpResponse.cs             # ApiHttpResponse<T>(Message, TraceId, Data)
│   │   └── ApiErrorResponse.cs            # ApiErrorResponse(Message, TraceId)
│   └── <Feature>/
│       └── <Action>Request.cs             # HTTP request contracts (1 type/file)
└── Controllers/
    ├── Public/                            # Thin MediatR-only controllers
    └── Admin/                             # Thin JWT/Admin MediatR-only controllers
```

---

## 3. Non-Negotiable Engineering Rules

1. **One Type Per File:** Every `class`, `record`, `struct`, `interface`, and `enum` lives in its own `.cs` file matching its type name (no nested private records/classes).
2. **`Handle(...)`-Only Handlers:** Every MediatR handler contains **only** its constructor and `Handle(...)`. Extract pure computation into `Helpers/` (in `Application`) and DB/cache/file/HTTP orchestration into `ReadServices/` or domain-specific repositories/adapters (in `Infrastructure`).
3. **Standard Return Types (No `IReadOnlyList<T>` / `object` / anonymous types):**
   - **Single item query:** `Task<ApiResponse<TDto>>`
   - **List / paginated query:** `Task<ApiResponse<PaginationDto<TDto>>>`
   - **Void write command:** `Task<ApiResponse>`
   - **Write command returning created/updated DTO:** `Task<ApiResponse<TDto>>`
   - Never return `object`, `IReadOnlyList<object>`, or anonymous `new { ... }` from handlers, read services, or controllers.
   - Reuse the **exact same `TDto`** whether returned singly (`ApiResponse<TDto>`) or as a list (`ApiResponse<PaginationDto<TDto>>`).
4. **Always Use `IMediator` (Not `ISender`):** Inject `IMediator _mediator` in controllers and services that dispatch commands/queries.
5. **Explicit Controller Signatures & Logging:**
   - Return `Task<ActionResult<ApiHttpResponse<T>>>` (never untyped `IActionResult` for JSON endpoints).
   - Include XML docs (`<summary>`, `<param>`, `<returns>`, `<response code="...">`) and `[ProducesResponseType]` attributes.
   - Log warnings with `TraceId` (`HttpContext.TraceIdentifier`) on failures and empty results.
   - Always check `if (!result.IsSuccess)` and return `BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier))` (or `NotFound(...)` when appropriate).
6. **ReadService Separation:**
   - Abstraction (`I<Name>ReadService`) lives in `Meezan.Application/Common/Interfaces/ReadServices/<Feature>/`.
   - Implementation + any DB/cache/file helpers live in `Meezan.Infrastructure/Persistence/ReadServices/<Feature>/`.
   - Register in `Meezan.Infrastructure/Extensions/<Feature>ServiceCollectionExtensions.cs` and call it from `Infrastructure/DependencyInjection.cs`.
7. **Zero Direct I/O in `Application` & Zero Direct Infra in `WebApi`:**
   - No `File.*`, `HttpClient`, EF Core, Dapper, Redis, MongoDB, or `Identity` managers outside `Meezan.Infrastructure`.
8. **Frontend Compatibility During Migration:**
   - When migrating an existing endpoint's HTTP envelope to `{ message, traceId, data }`, update its `web/` caller in the same step so both legacy and new shapes are handled safely during rollout (see `web/src/hooks/assistant/useAssistantRecommendations.ts`).

---

## 4. Copy-Pasteable Reference Examples

### A. Shared Models

```csharp
// Meezan.Application/Common/Models/Response/ApiResponse.cs
namespace Meezan.Application.Common.Models.Response;

public sealed class ApiResponse
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;

    public static ApiResponse Success(string message = "")
        => new() { IsSuccess = true, Message = message };

    public static ApiResponse Failure(string message)
        => new() { IsSuccess = false, Message = message };
}
```

```csharp
// Meezan.Application/Common/Models/Response/ApiResponseOfT.cs
namespace Meezan.Application.Common.Models.Response;

public sealed class ApiResponse<T>
{
    public bool IsSuccess { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ApiResponse<T> Success(T data, string message = "")
        => new() { IsSuccess = true, Message = message, Data = data };

    public static ApiResponse<T> Failure(string message)
        => new() { IsSuccess = false, Message = message, Data = default };
}
```

```csharp
// Meezan.Application/Common/Models/Dto/PaginationDto.cs
namespace Meezan.Application.Common.Models.Dto;

public sealed class PaginationDto<T>
{
    public int TotalPages { get; set; }
    public int TotalItems { get; set; }
    public List<T> Items { get; set; } = new();
}
```

```csharp
// Meezan.WebApi/Contracts/Common/ApiHttpResponse.cs
namespace Meezan.WebApi.Contracts.Common;

public sealed record ApiHttpResponse<T>(string Message, string TraceId, T? Data);

// Meezan.WebApi/Contracts/Common/ApiErrorResponse.cs
namespace Meezan.WebApi.Contracts.Common;

public sealed record ApiErrorResponse(string Message, string TraceId);
```

### B. List / Paginated Query (Live Reference: `Assistant / RecommendFunds`)

```csharp
// Application/Features/Assistant/Queries/RecommendFunds/RecommendFundsQuery.cs
public sealed record RecommendFundsQuery(
    List<string> Buckets,
    bool HalalOnly) : IRequest<ApiResponse<PaginationDto<FundRecommendationDto>>>;
```

```csharp
// Application/Features/Assistant/Queries/RecommendFunds/RecommendFundsQueryHandler.cs
public sealed class RecommendFundsQueryHandler
    : IRequestHandler<RecommendFundsQuery, ApiResponse<PaginationDto<FundRecommendationDto>>>
{
    private readonly IFundRecommendationsReadService _readService;

    public RecommendFundsQueryHandler(IFundRecommendationsReadService readService)
    {
        _readService = readService;
    }

    public async Task<ApiResponse<PaginationDto<FundRecommendationDto>>> Handle(
        RecommendFundsQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _readService.ReadRecommendationsAsync(
            request.Buckets,
            request.HalalOnly,
            cancellationToken);

        return ApiResponse<PaginationDto<FundRecommendationDto>>.Success(result);
    }
}
```

```csharp
// Application/Common/Interfaces/ReadServices/Assistant/IFundRecommendationsReadService.cs
public interface IFundRecommendationsReadService
{
    Task<PaginationDto<FundRecommendationDto>> ReadRecommendationsAsync(
        List<string> buckets,
        bool halalOnly,
        CancellationToken cancellationToken);
}
```

```csharp
// Infrastructure/Extensions/AssistantServiceCollectionExtensions.cs
public static class AssistantServiceCollectionExtensions
{
    public static IServiceCollection AddAssistantServices(this IServiceCollection services)
    {
        services.AddScoped<IFundRecommendationsReadService, FundRecommendationsReadService>();
        return services;
    }
}
```

```csharp
// WebApi/Controllers/Public/AssistantRecommendController.cs
[HttpPost("recommend-funds")]
[ProducesResponseType(typeof(ApiHttpResponse<PaginationDto<FundRecommendationDto>>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status400BadRequest)]
public async Task<ActionResult<ApiHttpResponse<PaginationDto<FundRecommendationDto>>>> RecommendFunds(
    [FromBody] RecommendFundsRequest request,
    CancellationToken cancellationToken)
{
    var result = await _mediator.Send(
        new RecommendFundsQuery(request.Buckets ?? new List<string>(), request.HalalOnly),
        cancellationToken);

    if (!result.IsSuccess)
    {
        _logger.LogWarning("Recommend funds failed | Reason={Reason} | TraceId={TraceId}",
            result.Message, HttpContext.TraceIdentifier);
        return BadRequest(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
    }

    if (result.Data == null || result.Data.Items.Count == 0)
    {
        _logger.LogWarning("Recommend funds returned empty | TraceId={TraceId}", HttpContext.TraceIdentifier);
        return Ok(new ApiHttpResponse<PaginationDto<FundRecommendationDto>>(
            "No fund recommendations found", HttpContext.TraceIdentifier, result.Data));
    }

    return Ok(new ApiHttpResponse<PaginationDto<FundRecommendationDto>>(
        "Fund recommendations retrieved successfully", HttpContext.TraceIdentifier, result.Data));
}
```

### C. Single-Item Query (Template)

```csharp
// Query
public sealed record GetFundByIdQuery(int FundId) : IRequest<ApiResponse<FundDetailDto>>;

// Handler (Handle-only!)
public sealed class GetFundByIdQueryHandler
    : IRequestHandler<GetFundByIdQuery, ApiResponse<FundDetailDto>>
{
    private readonly IFundDetailReadService _readService;

    public GetFundByIdQueryHandler(IFundDetailReadService readService)
    {
        _readService = readService;
    }

    public async Task<ApiResponse<FundDetailDto>> Handle(
        GetFundByIdQuery request,
        CancellationToken cancellationToken)
    {
        var result = await _readService.ReadByIdAsync(request.FundId, cancellationToken);
        if (result == null)
            return ApiResponse<FundDetailDto>.Failure("Fund not found");

        return ApiResponse<FundDetailDto>.Success(result);
    }
}

// Controller
[HttpGet("{id:int}")]
[ProducesResponseType(typeof(ApiHttpResponse<FundDetailDto>), StatusCodes.Status200OK)]
[ProducesResponseType(typeof(ApiErrorResponse), StatusCodes.Status404NotFound)]
public async Task<ActionResult<ApiHttpResponse<FundDetailDto>>> GetById(
    int id,
    CancellationToken cancellationToken)
{
    var result = await _mediator.Send(new GetFundByIdQuery(id), cancellationToken);
    if (!result.IsSuccess)
    {
        _logger.LogWarning("Get fund failed | FundId={FundId} | Reason={Reason} | TraceId={TraceId}",
            id, result.Message, HttpContext.TraceIdentifier);
        return NotFound(new ApiErrorResponse(result.Message, HttpContext.TraceIdentifier));
    }

    return Ok(new ApiHttpResponse<FundDetailDto>(
        "Fund retrieved successfully", HttpContext.TraceIdentifier, result.Data));
}
```

### D. Write Command (Template)

```csharp
// Command
public sealed record UpdateSettingCommand(string Key, string Value) : IRequest<ApiResponse>;

// Validator
public sealed class UpdateSettingCommandValidator : AbstractValidator<UpdateSettingCommand>
{
    public UpdateSettingCommandValidator()
    {
        RuleFor(x => x.Key).NotEmpty().MaximumLength(128);
        RuleFor(x => x.Value).NotNull();
    }
}

// Handler (Handle-only; cache invalidation handled by CacheInvalidationBehavior)
public sealed class UpdateSettingCommandHandler : IRequestHandler<UpdateSettingCommand, ApiResponse>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ISiteSettingRepository _repository;

    public UpdateSettingCommandHandler(IUnitOfWork unitOfWork, ISiteSettingRepository repository)
    {
        _unitOfWork = unitOfWork;
        _repository = repository;
    }

    public async Task<ApiResponse> Handle(
        UpdateSettingCommand request,
        CancellationToken cancellationToken)
    {
        var setting = await _repository.GetByKeyAsync(request.Key, cancellationToken);
        if (setting == null)
            return ApiResponse.Failure("Setting not found");

        setting.UpdateValue(request.Value);
        var saved = await _unitOfWork.SaveChangesAsync(cancellationToken);
        if (saved <= 0)
            return ApiResponse.Failure("Failed to update setting");

        return ApiResponse.Success("Setting updated successfully");
    }
}
```

---

## 5. Pre-Merge Verification Checklist

- [ ] Every new/edited `.cs` file contains **exactly 1 type** and matches its filename & namespace.
- [ ] Every MediatR handler contains **only constructor + `Handle(...)`**.
- [ ] Zero `IReadOnlyList<T>`, `object`, or anonymous `new { ... }` return types in new/migrated slices.
- [ ] Zero `ISender` in new/migrated code — use `IMediator`.
- [ ] All Controller actions return explicit `ActionResult<ApiHttpResponse<T>>` with XML docs, `[ProducesResponseType]`, `ILogger`, and `TraceId`.
- [ ] Zero Infrastructure / DB / Cache / File / Identity imports in `Domain`, `Application`, or `WebApi` controllers.
- [ ] `dotnet build backend/src/Meezan.WebApi/Meezan.WebApi.csproj -c Release --no-restore -m:1 /p:UseSharedCompilation=false /nodeReuse:false` → `0 Error(s)`.
- [ ] `dotnet test backend/tests/Meezan.ArchitectureTests/Meezan.ArchitectureTests.csproj --no-build --no-restore` → all pass.
- [ ] Relevant unit tests pass.
- [ ] `graphify update .` executed after code changes.
