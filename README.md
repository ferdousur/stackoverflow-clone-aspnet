# StackOverflow Clone — ASP.NET Core 10 / Clean Architecture

A Stack Overflow–style Q&A platform built with ASP.NET Core, Clean Architecture, CQRS (MediatR), EF Core, JWT Authentication, Redis caching, and centralized logging via Serilog + Seq. Fully containerized with Docker Compose.

---

## 1. Tech Stack

| Concern | Technology |
|---|---|
| Framework | ASP.NET Core 10 (Web API) |
| Architecture | Clean Architecture (Domain / Application / Infrastructure / Host) |
| CQRS / Mediator | MediatR (custom `ICommand` / `IQuery` abstractions) |
| Database | PostgreSQL + EF Core (Npgsql) |
| Auth | ASP.NET Identity + JWT Bearer |
| Validation | FluentValidation (via MediatR Pipeline Behavior) |
| Error handling | ErrorOr (railway-style results) + Global Exception Middleware |
| Caching | Redis (StackExchange.Redis) |
| Logging | Serilog → Seq (structured logging) |
| Containerization | Docker / Docker Compose |

---

## 2. Project Structure (Clean Architecture Layers)

```
StackOverflow/
├── StackOverflow.Domain/            # Entities only. Zero external dependencies.
├── StackOverflow.Application/       # Business logic: CQRS, DTOs, Validators, Interfaces
├── StackOverflow.Infrastructure/    # EF Core, Identity, Redis, Repositories (implementation)
└── StackOverflow.Host/              # API entry point: Controllers, Program.cs, Middleware
```

**Dependency direction:** `Host → Infrastructure → Application → Domain`
Domain never depends on anything. Application never depends on Infrastructure or Host.

### Domain Layer
Pure entities, no framework dependency:
```
Domain/Entities/
  UserProfile.cs        # business-side user info (NOT ApplicationUser — that's Identity, lives in Infrastructure)
  Question.cs
  Answer.cs
  QuestionVote.cs
  AnswerVote.cs
  Tag.cs
  QuestionTag.cs        # many-to-many junction (Question <-> Tag), composite key, no extra Id
```

Key design decisions:
- `ApplicationUser : IdentityUser<Guid>` lives in **Infrastructure**, not Domain — Identity is an infrastructure concern (auth/hashing/tokens), kept deliberately empty as an extension point.
- `UserProfile` is the real "center" of the app — `FirstName`, `LastName`, `ReputationScore`, `Bio`, etc. live here, not duplicated from `IdentityUser` (which already has Email/UserName/Phone).
- All business-facing FKs (`Question.UserProfileId`, `Answer.UserProfileId`, votes, etc.) point at `UserProfile`, **not** `ApplicationUser` — the app only needs `ApplicationUser` for login/register.
- No navigation property from `UserProfile` → `ApplicationUser` (would violate Domain→Infrastructure dependency rule); the FK relationship is configured manually via Fluent API in `ApplicationDbContext`.

### Application Layer
```
Application/
  Cores/
    Abstractions/        # ICommand, ICommand<T>, IQuery, IQuery<T>, ICommandHandler, IQueryHandler
    Behaviors/            # ValidationBehavior<TRequest,TResponse> — MediatR pipeline, auto-runs FluentValidation
  Features/
    User/Command/RegisterUser/
    Auth/Command/LogingUser/
    Questions/PostQuesiton/Command|Query/
    Questions/QuestionVotes/Command/
    Answers/PostAnswer/Command/
    Answers/AnswerVotes/Command/
    Answers/AcceptAnswer/Command/
  DTOs/
    Auth/   Question/   Answer/   AnswerQuestion/
  Interfaces/
    IUserService.cs
    IRepository<T>.cs
    ICacheService.cs
  Constants/
    Roles.cs              # const string Admin / User — single source of truth for role names
  CommonForPagination/
    PaginationParams.cs
    PagedResult.cs
```

Each feature folder holds 3 files side by side:
```
CreateQuestionCommand.cs           # the request (record)
CreateQuestionCommandHandler.cs    # the business logic
CreateQuestionCommandValidator.cs  # FluentValidation rules (auto-wired, zero code in handler)
```

### Infrastructure Layer
```
Infrastructure/
  Identity/
    ApplicationUser.cs : IdentityUser<Guid>      # empty — extension point only
    ApplicationRole.cs : IdentityRole<Guid>       # empty — extension point only
    UserService.cs                                # implements IUserService — Register/Login/JWT
  Persistence/
    Data/DbContext/ApplicationDbContext.cs        # IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
    Repositories/Repository.cs                    # generic IRepository<T>
    Repositories/QuestionRepository.cs             # specific repo for complex projection queries
  Caching/
    RedisCacheService.cs                          # implements ICacheService
  DependencyInjections.cs                          # AddInfrastructure(): DbContext, Identity, Redis, Repos
```

**Why a specific `QuestionRepository` alongside the generic one?**
`IRepository<T>` handles simple CRUD. Complex `Select()` projections joining Question + UserProfile + Answers + Votes + Tags can't be expressed generically — those live in a feature-specific repository.

### Host Layer
```
Host/
  Controllers/
    RegisterController, LoginController
    PostQuestionController, QuestionListController, QuestionDetailController
    AnswerQuestionController, AcceptedAnswerController
    QuestionUpVoteController, QuestionDownVoteController
    AnswerUpVoteController, AnswerDownVoteController
  Middleware/
    GlobalExceptionMiddleware.cs
  DependencyInjections.cs       # AddHost(): JWT Bearer authentication
  Program.cs
```

---

## 3. Core Architectural Patterns

### 3.1 CQRS via MediatR (custom abstractions)
```csharp
public interface ICommand<TResponse> : IRequest<TResponse> {}
public interface ICommandHandler<TCommand, TResponse> : IRequestHandler<TCommand, TResponse>
    where TCommand : IRequest<TResponse>;
// same pattern for IQuery / IQueryHandler
```
Every write operation is a `Command`, every read is a `Query`. Controllers only build the request object and call `_mediator.Send(...)`.

### 3.2 Result handling — ErrorOr
No exceptions for expected failures (not found, forbidden, validation, duplicate). Handlers return `ErrorOr<T>`:
```csharp
if (question == null)
    return Error.NotFound("Question.NotFound", "Question not found!");
```
Controllers translate this uniformly:
```csharp
if (result.IsError) return BadRequest(result.Errors);
return Ok(result.Value);
```

### 3.3 Validation Pipeline (FluentValidation + MediatR Behavior)
A single `ValidationBehavior<TRequest,TResponse>` intercepts **every** Command/Query before it reaches its Handler:
```
Request → ValidationBehavior (auto-detects matching Validator) → Handler
```
- If a `XCommandValidator` exists for `XCommand`, it runs automatically.
- If validation fails, an `ErrorOr` validation-error list is returned — **the Handler is never invoked**.
- Handlers stay 100% free of validation code.

Registered once in `Application/DependencyInjections.cs`:
```csharp
services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(IUserService).Assembly);
    cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
});
services.AddValidatorsFromAssembly(typeof(IUserService).Assembly);
```

Validators currently implemented: `RegisterUserCommandValidator`, `LoginUserCommandValidator`, `CreateQuestionCommandValidator`, `CreateAnswerCommandValidator`. (Vote/accept commands are Guid-only and skip validation — nothing meaningful to validate.)

### 3.4 Authentication & Authorization (JWT)
- Register/Login produce a JWT containing custom claims:
  - `UserId` (ApplicationUser.Id)
  - `ClaimTypes.Email`
  - `ClaimTypes.Role` (so `[Authorize(Roles = ...)]` works out of the box)
  - `UserProfileId` — **the key design decision**: baked into the token at issue time so every authenticated endpoint can read "who is making this business request" with zero extra DB round-trip.
- Default role on registration: `Roles.User`. Roles are seeded at startup (`RoleManager`, idempotent `RoleExistsAsync` check) — no migration-time seed data needed.
- Controllers read identity via `User.FindFirst("UserProfileId")!.Value` — no `IHttpContextAccessor` needed in Application layer (would violate layer boundaries); the Controller extracts the claim and passes it explicitly into the Command.

### 3.5 Business Rules Enforced at Handler Level
- A user **cannot answer their own question** (`Answer.UserProfileId == Question.UserProfileId` check).
- A user **cannot vote on their own question/answer** (self-vote forbidden).
- Only the **question author** can mark an answer as accepted.
- Switching a vote (UpVote ↔ DownVote) updates the existing `QuestionVote`/`AnswerVote` row and adjusts `ReputationScore` accordingly, instead of creating duplicate rows.
- `ReputationScore` never goes below 0 on downvote.

### 3.6 Caching Strategy (Redis)
`ICacheService` (Application) / `RedisCacheService` (Infrastructure):
```csharp
Task<T?> GetAsync<T>(string key);
Task SetAsync<T>(string key, T value, TimeSpan? expiry = null);
Task RemoveAsync(string key);
Task<long> IncrementAsync(string key);
```
- **View count**: `question:views:{id}` — incremented atomically with `StringIncrementAsync` on every Question Details request, then merged into the response DTO via `record with { ViewCount = ... }`. Kept Redis-only (not persisted to Postgres) — acceptable for an approximate "best-effort" counter, same tradeoff Stack Overflow itself makes.
- **Question list (page 1, no filter)**: cached for 5 minutes under `questions:list:page1`, invalidated whenever a new question is posted.
- **Persistence across restarts**: Redis configured with `--appendonly yes` (AOF) + a named Docker volume, so cached view counts survive container restarts without needing a custom DB-sync background job.

### 3.7 Centralized Logging (Serilog → Seq)
Configured in `Program.cs` via `builder.Host.UseSerilog(...)`, writing to Console + Seq. Structured logging templates (`{UserId}`, `{Path}`, etc.) instead of string interpolation, so fields are searchable/filterable in the Seq UI.

### 3.8 Global Exception Middleware
Wraps the whole pipeline; logs full exception details to Seq but returns a clean, generic JSON error to the client (no stack traces leaked), mapped per exception type where useful (e.g. `FluentValidation.ValidationException` → 400 with field errors).

---

## 4. Database Design (EF Core, Fluent API)

All relationships are configured explicitly in `ApplicationDbContext.OnModelCreating` — no reliance on EF Core convention-based inference, for full visibility and control.

| Relationship | Type |
|---|---|
| ApplicationUser ↔ UserProfile | 1:1 (manual FK, no nav. property — cross-layer) |
| UserProfile → Question | 1:N |
| UserProfile → Answer | 1:N |
| Question → Answer | 1:N |
| Question → QuestionVote | 1:N |
| Answer → AnswerVote | 1:N |
| UserProfile → QuestionVote / AnswerVote | 1:N |
| Question ↔ Tag | N:M via `QuestionTag` (composite PK: `QuestionId` + `TagId`) |

Tables: `AppUser` (renamed Identity table), `AspNetRoles`, `UserProfiles`, `Questions`, `Answers`, `QuestionVotes`, `AnswerVotes`, `Tags`, `QuestionTags`.

---

## 5. Required NuGet Packages (per project)

**Domain** — none (deliberately zero dependencies).

**Application**
```
MediatR
ErrorOr
FluentValidation
FluentValidation.DependencyInjectionExtensions
```

**Infrastructure**
```
Microsoft.AspNetCore.Identity.EntityFrameworkCore
Microsoft.EntityFrameworkCore.Design
Npgsql.EntityFrameworkCore.PostgreSQL
StackExchange.Redis
<FrameworkReference Include="Microsoft.AspNetCore.App" />   <!-- enables AddIdentity in a class library -->
```

**Host**
```
Microsoft.AspNetCore.OpenApi
Microsoft.EntityFrameworkCore.Design
Swashbuckle.AspNetCore
Serilog.AspNetCore
Serilog.Sinks.Seq
```

> Note: `Infrastructure` is a plain class library (`Microsoft.NET.Sdk`), not `Microsoft.NET.Sdk.Web`. To use ASP.NET Identity's `AddIdentity<,>()` extension there, add `<FrameworkReference Include="Microsoft.AspNetCore.App" />` to its `.csproj` — this is the correct industry pattern (gives access to the full ASP.NET Core API surface without making the library "Sdk.Web" or duplicating Identity registration in Host).

---

## 6. Configuration (`appsettings.json`)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=StackOverflow;Username=postgres;Password=postgres"
  },
  "JwtSettings": {
    "SecretKey": "ThisisMySecretKey-SuperSecretKey-ThisisMySecretKey-ThisisMySecretKey"
  },
  "Redis": {
    "ConnectionString": "localhost:6379,password=StackOverflow@123,abortConnect=false"
  },
  "Serilog": {
    "SeqUrl": "http://localhost:5341"
  }
}
```

This file (with `localhost`) is what your **local machine** uses — for `dotnet ef` commands, local debugging, Postman, etc. Because Docker Compose publishes each service's port to the host (`5432`, `6379`, `5341`), `localhost` correctly reaches the containers from outside Docker.

`docker-compose.yml` overrides these same keys with container-to-container hostnames (`postgres`, `redis`, `seq`) for the **API container itself** — that's a separate network context (container ↔ container, not host ↔ container).

---

## 7. Local Development Setup (from a clean clone)

### 7.1 Start infrastructure dependencies
```bash
docker run -d --name StackOverflow-postgres \
  -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=StackOverflow \
  -p 5432:5432 postgres:latest

docker run -d --name redis-cache -p 6379:6379 \
  redis:latest redis-server --requirepass "StackOverflow@123" --appendonly yes

docker run -d --name seq -e ACCEPT_EULA=Y -p 5341:80 \
  -v seq-data:/data datalust/seq:latest
```

### 7.2 Apply migrations
```bash
dotnet ef migrations add InitialMigration \
  --project StackOverflow.Infrastructure/StackOverflow.Infrastructure.csproj \
  --startup-project StackOverflow.Host/StackOverflow.Host.csproj

dotnet ef database update \
  --project StackOverflow.Infrastructure/StackOverflow.Infrastructure.csproj \
  --startup-project StackOverflow.Host/StackOverflow.Host.csproj
```

### 7.3 Run the API
```bash
dotnet run --project StackOverflow.Host
```
Swagger: `http://localhost:5018/swagger` (or whatever port `launchSettings.json` assigns)

---

## 8. Running Everything via Docker Compose (recommended)

```bash
docker-compose up -d --build
```

This starts 4 containers: `StackOverflow-postgres`, `redis-cache`, `seq`, `stackoverflow-api`.

**First time only** — the Postgres container starts empty, so run migrations against it (the port is published to `localhost:5432`, so the same local `dotnet ef` command from §7.2 works against the Dockerized DB too):
```bash
dotnet ef database update \
  --project StackOverflow.Infrastructure/StackOverflow.Infrastructure.csproj \
  --startup-project StackOverflow.Host/StackOverflow.Host.csproj
docker-compose restart api
```

### Access points
| Service | URL | Credentials |
|---|---|---|
| API / Swagger | `http://localhost:8080/swagger` | — |
| PostgreSQL | `localhost:5432` | `postgres` / `postgres`, db `StackOverflow` |
| Redis | `localhost:6379` | password `StackOverflow@123` |
| Seq (log dashboard) | `http://localhost:5341` | none (default local setup) |

### `docker-compose.yml` summary
```yaml
services:
  postgres:   # volume: postgres_data:/var/lib/postgresql   (note: no /data suffix — PG 18+ layout)
  redis:      # --appendonly yes for AOF persistence; named volume
  seq:        # ACCEPT_EULA=Y; named volume
  api:
    build: { context: ., dockerfile: StackOverflow.Host/Dockerfile }
    depends_on: [postgres, redis, seq]
    environment:
      ASPNETCORE_ENVIRONMENT: "Development"   # needed for Swagger to be exposed
      ConnectionStrings__DefaultConnection: "Host=postgres;..."
      Redis__ConnectionString: "redis:6379,password=StackOverflow@123"
      Serilog__SeqUrl: "http://seq:80"
      ASPNETCORE_URLS: "http://+:8080"
```
`Dockerfile` is multi-stage (SDK image to build/publish → slim ASP.NET runtime image to run), build context is the **solution root** (`.`) since the build needs all 4 `.csproj` files, not just Host's.

---

## 9. Example Requests

**Register**
```http
POST /api/Register
{
  "firstName": "Ferdousur",
  "lastName": "Rahman",
  "userName": "ferdousur",
  "email": "ferdousur.info@gmail.com",
  "password": "Test@1234"
}
```

**Login**
```http
POST /api/Login
{
  "userName": "ferdousur.info@gmail.com",
  "password": "Test@1234"
}
```
→ returns JWT. Paste into Swagger's **Authorize** button as `Bearer <token>`.

**Post a question** (requires auth)
```http
POST /api/PostQuestion
{
  "title": "What is MediatR in ASP.NET Core?",
  "description": "I want to understand how MediatR works with Clean Architecture.",
  "tagsNames": ["c#", "mediatr", "asp.net-core"]
}
```

**List questions** (public, paginated, optional tag filter)
```
GET /api/QuestionList?pageNumber=1&pageSize=10&tagName=c%23
```

**Question details** (public — increments Redis view count)
```
GET /api/QuestionDetail/{id}
```

**Post an answer / vote / accept** — all under their respective `[Authorize]`-protected controllers, identity and target ids taken from JWT claim + route, never from request body.

---

## 10. Implemented Features (checklist)

- [x] User registration & login (JWT, role-based, `UserProfileId` claim)
- [x] Role seeding at startup (`User`, `Admin`)
- [x] Post question (with tags, dedup-aware tag creation)
- [x] Post answer (self-answer blocked)
- [x] Accept answer (author-only, self-accept blocked)
- [x] Upvote/downvote question & answer (switchable, self-vote blocked, reputation adjusted, floor at 0)
- [x] Paginated question list with tag filter + author/answer-count/vote-count/tags projection
- [x] Question detail view (answers, accepted status, vote counts, view count)
- [x] FluentValidation pipeline (auto-wired via MediatR behavior)
- [x] Global exception handling middleware
- [x] Structured logging → Seq
- [x] Redis caching (view counts + latest-questions list, with invalidation)
- [x] Full Docker Compose stack (Postgres, Redis, Seq, API)

## 11. Roadmap / Not Yet Done

- [ ] CI/CD pipeline → Azure deployment (Linux server)
- [ ] Redis cache-warming on startup (optional, low priority for this project's scale)
- [ ] Background job to periodically persist view counts to Postgres (current approach: Redis AOF persistence only — acceptable tradeoff for an approximate counter)

---

## 12. Key Lessons / Decisions Worth Remembering

1. **Generic Repository breaks down for complex reads.** `IRepository<T>` is fine for CRUD; anything needing `Select()` projections across joined tables needs a feature-specific repository.
2. **MediatR Pipeline Behaviors are the correct home for cross-cutting concerns** (validation, eventually logging/caching) — write once, apply everywhere, keep Handlers focused on business logic only.
3. **Claims should carry what handlers need, not just what auth needs.** Putting `UserProfileId` in the JWT avoids an extra DB lookup in every authenticated handler.
4. **Class libraries can use ASP.NET Identity** via `<FrameworkReference Include="Microsoft.AspNetCore.App" />` — no need to mark Infrastructure as `Sdk.Web` or move Identity setup to Host.
5. **Local vs. container hostnames are a real, separate concern** — `appsettings.json` (host machine perspective) and `docker-compose.yml` environment overrides (container-network perspective) intentionally differ; both are correct for their context.
6. **PostgreSQL 18+ changed its default data directory layout** — mount the volume at `/var/lib/postgresql`, not `/var/lib/postgresql/data`, or the container restart-loops.
