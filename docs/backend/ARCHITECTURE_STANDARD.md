# Meezan Architecture Standard (Locked — Clean Architecture + Pure CQRS / MediatR + Typed Frontend Contracts)

**Status:** Locked & enforced across **100% of Meezan** (Backend Phases 0–4 + Frontend Phase 5). Every new feature or edit MUST follow this blueprint — do not introduce alternate patterns.
Reference implementation: **`Features/Assistant/` (`RecommendFunds`)** + **`web/src/lib/api/contracts.ts`**.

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

## 5. Automated Architecture Guardrails (`Meezan.ArchitectureTests` — `14/14` Passing)

These rules are permanently enforced by `backend/tests/Meezan.ArchitectureTests/CleanArchitectureGuardrailTests.cs` (plus existing tests in the same project):

1. `Application_Should_Not_DependOn_DataAccess_Or_CacheDrivers` — zero references in `Meezan.Application` to `Dapper`, `StackExchange.Redis`, `MongoDB`, `Microsoft.EntityFrameworkCore`, `Meezan.Infrastructure`, or `Meezan.WebApi`.
2. `WebApi_Controllers_Should_Only_DependOn_IMediator_And_ILogger` — controllers inject **only** `IMediator` and `ILogger<T>`.
3. `No_Source_Code_Should_Use_ISender` — zero `\bISender\b` references in `backend/src/**/*.cs`.
4. `Handlers_Should_Not_Return_RawObject_Or_IReadOnlyListOfObject` — no raw `object` or `IReadOnlyList<object>` responses.
5. `MediatR_Handlers_Should_Only_Contain_Handle_Method` — handlers contain **only** constructor + `Handle(...)`; helper logic lives in dedicated classes.
6. `All_Source_Files_Should_Contain_AtMost_One_Type` — strictly **1 type per `.cs` file** across `backend/src/`.
7. `All_MediatR_Requests_Should_Not_Return_Legacy_Result` — `0` MediatR handlers return legacy `Result` / `Result<T>`; all `115/115` use `ApiResponse` / `ApiResponse<T>`.

Additional non-negotiable rule:
- Use **`ICurrentUser`** inside MediatR handlers/services instead of reading `ClaimTypes` / `User.FindFirstValue` in controllers.

---

## 6. Frontend (`web/`) API Contract Standard

- **Single API Facade:** All backend HTTP requests go through `apiFetch` in `web/src/lib/api.ts` (never raw ad-hoc `fetch` calls for API endpoints).
- **Single Envelope Source:** `web/src/lib/api/contracts.ts` defines `ApiHttpResponse<T>`, `ApiHttpMessageResponse`, `ApiErrorResponse`, `PaginationDto<T>`, and `PaginatedOrList<T>`.
- **Automatic Unwrapping & Normalization:**
  - `apiFetchUncached` and `refreshAccessToken` automatically call `unwrapApiResponse<T>` on JSON payloads.
  - List/paginated callers normalize via `unwrapPagination<T>` or `unwrapPaginationItems<T>` (backward compatible with legacy `{ items, totalCount }` and `T[]`).
- **Typed Errors & TraceId:** Failed calls throw `ApiError(message, status, traceId)`. Admin error notifications format errors via `formatApiError(err, fallback, true)` so `TraceId` is visible for debugging.
- **No `web/AGENTS.md` edits:** Preserve generated Next.js rules verbatim.

---

## 7. Adding a New Feature Checklist (Backend + Frontend)

1. **Application:** Add `Commands/<Action>/` or `Queries/<Query>/` with `<Name>Command.cs` / `<Name>Query.cs` returning `ApiResponse` or `ApiResponse<TDto>` (or `ApiResponse<PaginationDto<TDto>>`). One type per file; handler has **constructor + `Handle` only**.
2. **Infrastructure:** Place DB/Dapper/cache/file/external I/O behind an `Application` interface (`I<Name>ReadService`, repository, or integration service). Keep Dapper SQL aliases **identical** to record constructor parameter names.
3. **WebApi Controller:** Inject only `IMediator` + `ILogger<T>`. Return explicit `Task<ActionResult<ApiHttpResponse<T>>>` or `Task<ActionResult<ApiHttpMessageResponse>>` with XML docs, `[ProducesResponseType]`, `ApiErrorResponse`, and `TraceId`. Use `ICurrentUser` in handlers, never `ClaimTypes` in controllers.
4. **Frontend (`web/`):** Call via `apiFetch<T>` from `@/lib/api`. For paginated/list responses use `PaginatedOrList<T>` + `unwrapPagination<T>` / `unwrapPaginationItems<T>`. In admin hooks, display errors with `formatApiError(err, fallback, true)`.
5. **Verify:**
   - `dotnet build backend/src/Meezan.WebApi/Meezan.WebApi.csproj -c Release` → `0 Error(s)`
   - `dotnet test backend/tests/Meezan.ArchitectureTests/Meezan.ArchitectureTests.csproj` → `14/14 passed`
   - `cd web; npx vitest run; npx tsc --noEmit; npm run build` → `0` failures/errors
6. **Sync Knowledge Graph:** Run `graphify update .` after any code modification.
