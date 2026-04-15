# .NET Clean Architecture Template (EF Core)

A production-ready .NET 10 Clean Architecture template demonstrating CQRS, the Result pattern, FluentValidation pipeline behaviors, and auto-discovered Minimal API endpoints backed by PostgreSQL via EF Core.

## Architecture

```
                    +---------------------+
                    |        Api          |  Minimal API endpoints, Program.cs
                    |  (Composition Root) |  Maps HTTP <-> Commands/Queries
                    +----------+----------+
                               |
              +----------------+----------------+
              |                                 |
   +----------v----------+          +-----------v-----------+
   |     Application      |          |    Infrastructure     |
   |  Commands, Queries,  |<---------+  EF Core DbContext,   |
   |  Handlers, Validators|          |  Repository impls     |
   +----------+-----------+          +-----------------------+
              |
   +----------v----------+
   |       Domain         |
   |  Entities, Value     |
   |  Objects, Invariants |
   +-----------------------+
```

**Dependency rules (strict):**
- Domain references nothing.
- Application references Domain only.
- Infrastructure references Application (and Domain transitively).
- Api references Application and Infrastructure (for DI wiring only).

## What's Included

| Feature | Implementation |
|---|---|
| **CQRS** | [NanoMediator](https://github.com/dobjek/NanoMediator) -- lightweight MediatR drop-in (~130 lines) |
| **Result pattern** | `Result` / `Result<T>` with structured `Error` (code, type, field errors) |
| **Validation pipeline** | `ValidationBehavior<TRequest, TResponse>` + FluentValidation |
| **API error responses** | RFC 9457 ProblemDetails via `ApiResultHelper` |
| **Endpoint auto-discovery** | `IEndpoint` interface + assembly scanning |
| **EF Core + PostgreSQL** | Npgsql provider, snake_case naming convention |
| **API documentation** | OpenAPI + [Scalar](https://scalar.com) UI |

## Quick Start

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL (local or Docker)

### 1. Start PostgreSQL

```bash
docker run -d --name clean-arch-pg \
  -e POSTGRES_DB=clean_arch_demo \
  -e POSTGRES_PASSWORD=postgres \
  -p 5432:5432 \
  postgres:17
```

### 2. Run the API

```bash
cd src/Api
dotnet run
```

EF Core migrations are auto-applied on startup in Development mode.

### 3. Explore

- **Scalar API docs:** https://localhost:5001/scalar/v1
- **OpenAPI spec:** https://localhost:5001/openapi/v1.json

### 4. Test the endpoints

```bash
# Create a product
curl -X POST https://localhost:5001/api/products \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Widget",
    "description": "A fine widget",
    "sku": "WDG-001",
    "priceCents": 1999,
    "currency": "USD",
    "categoryId": 1
  }'

# Get all products
curl https://localhost:5001/api/products

# Get by ID (replace with actual GUID from create response)
curl https://localhost:5001/api/products/{publicId}
```

## Layer Responsibilities

### Domain (`src/Domain`)
Pure C# entities and value objects. No framework dependencies. Contains `BaseEntity` (int Id + Guid PublicId), `Product`, and `Category`.

### Application (`src/Application`)
Use-case orchestration via CQRS. Defines:
- **Commands** (`ICommand<T>`) and **Queries** (`IQuery<T>`) -- marker interfaces wrapping `IRequest<Result<T>>`
- **Handlers** implementing `ICommandHandler<T, TResponse>` / `IQueryHandler<T, TResponse>`
- **Validators** (FluentValidation) auto-wired via `ValidationBehavior`
- **Repository interfaces** (ports) in `Abstractions/Data/`
- **Response DTOs** and mapping classes per feature

### Infrastructure (`src/Infrastructure`)
Implements Application interfaces:
- `ApplicationDbContext` with PostgreSQL + snake_case convention
- `ProductRepository` implementing `IProductRepository`

### Api (`src/Api`)
Composition root. Thin endpoint layer:
- `IEndpoint` implementations auto-discovered at startup
- `ApiResultHelper` maps `Result<T>` to HTTP responses with ProblemDetails
- No business logic -- parse, dispatch, map

## CQRS Pattern

Every operation flows through NanoMediator:

```
HTTP Request
  -> Endpoint (parse + dispatch)
    -> ValidationBehavior (FluentValidation)
      -> Handler (business logic)
        -> Repository (data access)
      <- Result<T> (success or structured error)
    <- Result<T> (or validation failure)
  <- IResult (Ok / ProblemDetails)
```

Commands mutate state. Queries read state. Both return `Result<T>` -- handlers never throw exceptions to callers.

## Result Pattern

All handlers return `Result` or `Result<T>`:

```csharp
// Success
return Result.Success(ProductMappings.ToResponse(created));

// Not found
return Result.Failure<ProductResponse>(
    Error.NotFound($"Product '{id}' not found."));

// Validation failure (from pipeline behavior)
var error = new Error(Code.E400BadRequest, "Validation failed", ErrorType.Validation, fieldErrors);
return ResultFactory.FailureOf<TResponse>(error);
```

The `Error` record carries:
- **Code** -- HTTP-aligned enum (E400, E404, E409, E500...)
- **Description** -- human-readable message
- **ErrorType** -- semantic category (Validation, NotFound, Conflict...)
- **FieldErrors** -- per-property validation errors (`Dictionary<string, string[]>`)
- **Exception** -- original exception (shown only in dev environments)

`ApiResultHelper` maps this to RFC 9457 ProblemDetails with `errorCode`, `errorType`, and `errors` extensions.

## Configuration

| Setting | Default | Description |
|---|---|---|
| `ConnectionStrings:Database` | localhost PostgreSQL | Npgsql connection string |

Override via environment variables: `ConnectionStrings__Database=Host=...`

---

Built by [Eugene Dobrenko](https://github.com/dobjek)
