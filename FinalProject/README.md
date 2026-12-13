# Expense Tracker API – Final Backend Project (Assignment 2)

**GitHub repository:** https://github.com/Barsmiko1/evolution-portfolio (this folder: `FinalProject`)

The final version of the Expense Tracker that was built step by step in Milestones 01–05
(see the [main README](../README.md)). It is a small but complete backend:
ASP.NET Core Web API + Entity Framework Core + SQL Server + JWT login + layered architecture.

## Contents

- [Features](#features)
- [Architecture](#architecture)
- [Database](#database)
- [Authentication and authorization](#authentication-and-authorization)
- [Endpoints](#endpoints)
- [Validation and error handling](#validation-and-error-handling)
- [How to run](#how-to-run)
- [Defense walkthrough](#defense-walkthrough)
- [How the final version evolved](#how-the-final-version-evolved)
- [Documentation used](#documentation-used)

## Features

| Requirement | Where |
|---|---|
| ASP.NET Core Web API | `ExpenseTracker.Api` (.NET 10, controllers) |
| relational database (SQL Server) | SQL Server 2022, database `ExpenseTrackerDb` |
| Entity Framework Core | `Data/AppDbContext.cs`, repositories in `Repositories/` |
| EF Core migration | `Data/Migrations/…_InitialCreate.cs` |
| at least three entities | `User`, `Category`, `Expense` (`Models/`) |
| relationships | `User 1 — * Expense`, `Category 1 — * Expense` |
| layered architecture | Controllers → Services → Repositories → EF Core → SQL Server |
| Dependency Injection | `Program.cs` (`AddDbContext`, `AddScoped`, `AddSingleton`) |
| DTOs | `Dtos/` |
| validation | DTO attributes + service rules |
| correct HTTP status codes | 200, 201, 204, 400, 401, 403, 404 (and 409) |
| authentication | register + login with JWT bearer tokens |
| password security | PBKDF2-SHA256, 600 000 iterations, random salt per user |
| authorization | `[Authorize]` on `ExpensesController` and `GET /api/auth/me` |
| ownership rules | `ExpenseService.GetOwnedExpense` → 403 for another user's expense |
| realistic sample data | `Data/DataSeeder.cs` (2 users, 19 expenses) + 6 categories in the migration |
| filtering, joining, aggregation | `ExpenseRepository.GetPage`, `GetCategoryTotals`, `Database/queries.sql` |

**Bonus features:** search, filtering, sorting and pagination on `GET /api/expenses`,
a reporting endpoint (`GET /api/expenses/summary`), Swagger UI with an "Authorize" button,
and Docker (`docker-compose.yml` starts SQL Server and the API).

## Architecture

```
Client or Swagger UI
   |  HTTP + JSON, "Authorization: Bearer <token>"
   v
Controllers   (AuthController, CategoriesController, ExpensesController)
   |  read the current user from the token, call a service, choose the status code
   v
Services      (AuthService, CategoryService, ExpenseService)
   |  business rules, validation, ownership checks, DTO <-> entity mapping
   v
Repositories  (UserRepository, CategoryRepository, ExpenseRepository + interfaces)
   |  all database access, LINQ queries
   v
Entity Framework Core  (AppDbContext, migrations)
   |  turns LINQ into SQL
   v
SQL Server    (ExpenseTrackerDb)
```

```
ExpenseTracker.Api/
├── Controllers/     HTTP endpoints only, no SQL and no business rules
├── Dtos/            request and response classes with validation attributes
├── Services/        business logic and validation
├── Repositories/    data access with EF Core (interfaces + classes)
├── Data/            AppDbContext, DataSeeder, Migrations
├── Models/          entities: User, Category, Expense (+ CategoryTotal for the report)
├── Security/        PasswordHasher, TokenService, JwtSettings, CurrentUser
├── Errors/          our exceptions + AppExceptionHandler (exception -> status code)
├── OpenApi/         Bearer security scheme for Swagger UI
└── Program.cs       Dependency Injection and the request pipeline
```

- **Controllers** are very small. They never use `AppDbContext`. They do not have try/catch either:
  the services throw `ValidationException`, `NotFoundException`, `ForbiddenException`, `ConflictException`
  or `UnauthorizedException`, and `Errors/AppExceptionHandler.cs` (an `IExceptionHandler`) turns them into
  400/404/403/409/401 with a ProblemDetails body.
- **Services** know the rules ("the date can not be in the future", "you can only change your own expense").
- **Repositories** are the only classes that talk to the database.
- **Dependency Injection** (`Program.cs`) creates everything. Repositories and services are *scoped*
  (one per request, like the `DbContext`), `TokenService` and `JwtSettings` are singletons.

## Database

SQL Server 2022. The tables are created by the EF Core migration `InitialCreate`.

```
Users                         Categories
--------------------          -------------------
Id            int PK          Id     int PK
Username      nvarchar(20)    Name   nvarchar(50)  UNIQUE
              UNIQUE
PasswordHash  nvarchar(100)
PasswordSalt  nvarchar(100)
CreatedAt     datetime2
     | 1                           | 1
     |                             |
     | *                           | *
Expenses
-------------------------------------------
Id          int PK
Title       nvarchar(100)
Amount      decimal(18,2)
Date        date
Note        nvarchar(500) NULL
CreatedAt   datetime2
UserId      int FK -> Users.Id       ON DELETE CASCADE
CategoryId  int FK -> Categories.Id  ON DELETE NO ACTION (restrict)
```

Design decisions:

- `Amount` is `decimal(18,2)` (`HasPrecision(18, 2)`), because money must be exact.
- `Date` is `date` (no time), because an expense happens on a day.
- Deleting a user deletes the user's expenses (**cascade**). A category that is still used **can not** be deleted
  (`DeleteBehavior.Restrict`, SQL Server makes it `NO ACTION`). Only one cascade path, so SQL Server does not
  complain about "multiple cascade paths" (EF Core cascade delete docs).
- `Username` and `Category.Name` have **unique indexes**. EF Core also creates indexes on the foreign keys.
- **Sample data:** the 6 categories are static, so they are in the migration with `HasData`.
  The users need hashed passwords, so they are added by `UseSeeding` (`Data/DataSeeder.cs`), as the EF Core
  data seeding docs recommend. Sample users: **anna / Demo1234** and **bob / Demo1234**.

**Queries.** The API's queries are written in LINQ in `Repositories/ExpenseRepository.cs`:

| What | LINQ | SQL that EF Core makes |
|---|---|---|
| join | `.Include(e => e.Category)` | `INNER JOIN Categories` |
| filter | `.Where(e => e.UserId == userId)` + optional search / category / date range | `WHERE … AND …` |
| search | `e.Title.Contains(search)` | `LIKE '%…%'` |
| sort + paging | `.OrderBy(…).ThenBy(e => e.Id).Skip(…).Take(…)` | `ORDER BY … OFFSET … FETCH` |
| aggregation | `.GroupBy(…).Select(g => new { Count = g.Count(), Total = g.Sum(…) })` | `GROUP BY` with `COUNT`, `SUM` |

`Database/queries.sql` has the same ideas written by hand in T-SQL (JOIN, WHERE, LIKE, GROUP BY, HAVING,
LEFT JOIN, monthly totals), to show in SSMS / Azure Data Studio during the defense.

## Authentication and authorization

1. `POST /api/auth/register` saves the user with a **PBKDF2** hash (SHA256, 600 000 iterations, 16-byte random salt,
   compared with `CryptographicOperations.FixedTimeEquals`). The real password is never saved or returned.
2. `POST /api/auth/login` checks the password and returns a **JWT** token that is valid for 60 minutes.
   The token is signed with HMAC-SHA256 and contains `sub` (user id) and `unique_name` (username).
   A wrong username and a wrong password give the same message, so nobody can guess usernames.
3. The client sends the token in every request: `Authorization: Bearer <token>`.
4. `[Authorize]` on `ExpensesController` and on `GET /api/auth/me` means: no token or a bad token → **401 Unauthorized**.
5. **Current user:** `Security/CurrentUser.GetId(User)` reads the user id from the token's `sub` claim.
   The client can not choose the user id any more (in Milestone 05 it was part of the address).
6. **Ownership:** `ExpenseService.GetOwnedExpense` loads the expense and compares `expense.UserId` with the current user.
   Another user's expense → **403 Forbidden**, an expense that does not exist → **404 Not Found**.
   The list endpoints only ever query `WHERE UserId = <current user>`.

**Note about the design.** Microsoft's JWT docs say that in production an API should not create its own tokens
from a username and password, but get them from an identity provider (OpenID Connect) with asymmetric keys.
For this course project the API issues the tokens itself, because registration and login are part of the
assignment. The signing key in `appsettings.Development.json` is only for development; in production it would
come from an environment variable or a secret store (Microsoft "Safe storage of app secrets" docs).

## Endpoints

| Method | Address | Login | Status codes |
|---|---|---|---|
| POST | `/api/auth/register` | – | 201, 400, 409 |
| POST | `/api/auth/login` | – | 200, 400, 401 |
| GET | `/api/auth/me` | yes | 200, 401 |
| GET | `/api/categories` | – | 200 |
| GET | `/api/categories/{id}` | – | 200, 404 |
| GET | `/api/expenses?search=&categoryId=&from=&to=&sortBy=&sortDirection=&page=&pageSize=` | yes | 200, 400, 401 |
| GET | `/api/expenses/summary?from=&to=` | yes | 200, 400, 401 |
| GET | `/api/expenses/{id}` | yes | 200, 401, 403, 404 |
| POST | `/api/expenses` | yes | 201 (+ `Location` header), 400, 401 |
| PUT | `/api/expenses/{id}` | yes | 200, 400, 401, 403, 404 |
| DELETE | `/api/expenses/{id}` | yes | 204, 401, 403, 404 |

Query options of `GET /api/expenses`: `search` (title or note), `categoryId`, `from` / `to` (dates),
`sortBy` = `date` | `amount` | `title`, `sortDirection` = `asc` | `desc`, `page` (from 1), `pageSize` (1–50).
The answer has `items`, `page`, `pageSize`, `totalCount` and `totalPages`.

Example body for POST and PUT:

```json
{
  "title": "Train to Kaunas",
  "amount": 7.50,
  "categoryId": 2,
  "date": "2026-12-12",
  "note": "Weekend trip"
}
```

## Validation and error handling

Two levels of validation:

1. **DTO attributes** (`[Required]`, `[StringLength]`, `[Range]`) – `[ApiController]` answers
   **400** with a list of all broken fields before the controller runs.
2. **Service rules** – rules that need logic or the database:
   - username: only letters and digits, not taken (→ 409)
   - password: at least 8 characters with at least one letter and one digit
   - expense: title not empty, category must exist, date not in the future and not before 2000
   - list: `sortBy` / `sortDirection` must be allowed values, `from` must be before `to`

All errors use the standard **ProblemDetails** JSON format, for example:

```json
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.5.4",
  "title": "Forbidden",
  "status": 403,
  "detail": "Expense 1 belongs to another user."
}
```

## How to run

You need the **.NET 10 SDK** and a **SQL Server**. Choose one of the options.

### Option A – Docker (SQL Server and the API together)

```
cd FinalProject
docker compose up --build
```

Open <http://localhost:8080/swagger>. The database is created, migrated and filled with sample data automatically.
Stop with `Ctrl+C`, remove with `docker compose down` (add `-v` to delete the database too).

### Option B – SQL Server in Docker, API with dotnet run (good for development)

```
cd FinalProject
docker compose up -d db
cd ExpenseTracker.Api
dotnet tool restore
dotnet ef database update
dotnet run --launch-profile http
```

Open <http://localhost:5140/swagger>. In Visual Studio just press F5.

### Option C – Windows with SQL Server LocalDB (comes with Visual Studio)

Change the connection string in `ExpenseTracker.Api/appsettings.Development.json` to

```
Server=(localdb)\\MSSQLLocalDB;Database=ExpenseTrackerDb;Trusted_Connection=True;TrustServerCertificate=True
```

then run `dotnet tool restore`, `dotnet ef database update` and `dotnet run` (or F5).

**Notes**

- In Development the API also runs `Database.Migrate()` when it starts, so `dotnet ef database update` is optional.
  For production the EF Core docs recommend SQL scripts or migration bundles (`dotnet ef migrations script`).
- `dotnet-ef` is a local tool (`FinalProject/dotnet-tools.json`, version 10.0.16), `dotnet tool restore` installs it.
- SQL Server container images are made for x86-64. On an Apple Silicon Mac Docker runs them with emulation.
  It works for development, but Microsoft does not officially support it.
- `Microsoft.Bcl.Cryptography` is referenced directly in version 10.0.16, because the older version that
  `Microsoft.Data.SqlClient` brings in has a known vulnerability (CVE-2026-128145).

### Using Swagger

1. `POST /api/auth/login` with `{"username": "anna", "password": "Demo1234"}`.
2. Copy the `token` from the answer.
3. Click **Authorize** at the top and paste the token.
4. Now the protected endpoints work. `ExpenseTracker.Api.http` has the same requests for Visual Studio / VS Code.

## Defense walkthrough

| # | What to show | How |
|---|---|---|
| 1 | The database | SSMS / Azure Data Studio (server `localhost,1433`, user `sa`), the 3 tables, the foreign keys, `__EFMigrationsHistory`, run `Database/queries.sql` |
| 2 | The running API | `docker compose up` or `dotnet run`, open Swagger |
| 3 | Registration and login | `POST /api/auth/register` (201), wrong password on login (401), correct login (200 + token) |
| 4 | A protected endpoint | `GET /api/expenses` without token → 401, Authorize in Swagger, again → 200 |
| 5 | A CRUD operation | `POST` (201) → `GET {id}` (200) → `PUT` (200) → `DELETE` (204) → `GET {id}` (404) |
| 6 | Validation with incorrect input | `POST /api/expenses` with `{"title":"","amount":-3,"categoryId":99}` → 400; a future date → 400 |
| 7 | Owner-specific data | log in as **bob**, `GET /api/expenses/1` (anna's) → **403**; the list only shows bob's expenses |
| 8 | Architecture in code | `ExpensesController` → `ExpenseService.UpdateExpense` → `ExpenseRepository.Update` → `AppDbContext` |
| 9 | Evolution | table below and the main README |

## How the final version evolved

| | Milestone 05 (Web API) | Final project | Why it changed |
|---|---|---|---|
| Database | SQLite file | **SQL Server** | the course prefers SQL Server, it is a real database server |
| Data access | Dapper + hand-written SQL, `schema.sql` | **EF Core** + LINQ, **migrations** | EF Core creates and updates the tables from the C# classes, migrations keep the history of the schema |
| Who is the user? | `userId` in the address (`/api/users/{userId}/expenses`), anybody could use any id | **JWT token**, `/api/expenses`, user id from the token | fixes the "known limit" of Milestone 05 |
| Protected endpoints | none | `[Authorize]` → 401 without a valid token | authentication |
| Another user's expense | 404 | **403 Forbidden** | clearer authorization rule |
| Error handling | try/catch in every controller action | custom exceptions + one `IExceptionHandler` | controllers stay small, every error has the same ProblemDetails format |
| DTO mapping | in the controllers | in the **services** | controllers only handle HTTP |
| List endpoint | all expenses, optional search | search + filters + sorting + **paging** | big lists are not sent at once |
| Report | totals per category | totals per category with date range + overall total | |
| Sample data | none | categories in the migration + 2 users and 19 expenses | easier demo and testing |
| Password rules | at least 6 characters | at least 8 with a letter and a digit | stronger passwords |
| Running | `dotnet run` | `dotnet run` or **Docker Compose** | the same setup on every machine |

What stayed from the earlier milestones:

- the **domain** (users, categories, expenses, owner-specific data) from Milestone 03
- the **layers** (presentation/controllers → services → repositories) from Milestone 03
- the **PBKDF2 password hashing** (`PasswordHasher`) from Milestone 03
- the **DTOs, validation attributes and status codes** from Milestone 05
- the **relationships** `Users 1—* Expenses` and `Categories 1—* Expenses` from Milestone 04

## Documentation used

- EF Core: [SQL Server provider](https://learn.microsoft.com/en-us/ef/core/providers/sql-server/),
  [DbContext configuration](https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/),
  [dotnet ef CLI](https://learn.microsoft.com/en-us/ef/core/cli/dotnet),
  [applying migrations](https://learn.microsoft.com/en-us/ef/core/managing-schemas/migrations/applying),
  [one-to-many relationships](https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many),
  [cascade delete](https://learn.microsoft.com/en-us/ef/core/saving/cascade-delete),
  [data seeding](https://learn.microsoft.com/en-us/ef/core/modeling/data-seeding),
  [entity properties](https://learn.microsoft.com/en-us/ef/core/modeling/entity-properties),
  [indexes](https://learn.microsoft.com/en-us/ef/core/modeling/indexes),
  [pagination](https://learn.microsoft.com/en-us/ef/core/querying/pagination)
- Security: [JWT bearer authentication](https://learn.microsoft.com/en-us/aspnet/core/security/authentication/configure-jwt-bearer-authentication?view=aspnetcore-10.0),
  [JsonWebTokenHandler.CreateToken](https://learn.microsoft.com/en-us/dotnet/api/microsoft.identitymodel.jsonwebtokens.jsonwebtokenhandler.createtoken),
  [SecurityTokenDescriptor](https://learn.microsoft.com/en-us/dotnet/api/microsoft.identitymodel.tokens.securitytokendescriptor),
  [simple authorization](https://learn.microsoft.com/en-us/aspnet/core/security/authorization/simple?view=aspnetcore-10.0),
  [app secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets?view=aspnetcore-10.0),
  [OWASP Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- API: [handle errors](https://learn.microsoft.com/en-us/aspnet/core/web-api/handle-errors?view=aspnetcore-10.0),
  [error handling / IExceptionHandler](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/error-handling?view=aspnetcore-10.0),
  [customize OpenAPI (Bearer scheme)](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/customize-openapi?view=aspnetcore-10.0),
  [Swagger UI](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/using-openapi-documents?view=aspnetcore-10.0),
  [model validation](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-10.0)
- Docker: [SQL Server container quickstart](https://learn.microsoft.com/en-us/sql/linux/quickstart-install-connect-docker?view=sql-server-ver16),
  [ASP.NET Core Docker images](https://learn.microsoft.com/en-us/aspnet/core/host-and-deploy/docker/building-net-docker-images?view=aspnetcore-10.0),
  [Compose file reference](https://docs.docker.com/reference/compose-file/)
