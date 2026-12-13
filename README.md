# Expense Tracker – Evolution Portfolio

**GitHub repository:** https://github.com/Barsmiko1/evolution-portfolio

> **Assignment 2 – Final Backend Project:** the final version of this project is in the
> [`FinalProject`](FinalProject/README.md) folder (ASP.NET Core Web API, EF Core, SQL Server,
> JWT authentication, ownership rules). Its README also explains how it evolved from the milestones below.

## Project idea

**Expense Tracker** is a program that helps a person write down the money they spend.
Every expense has a title, an amount, a category (Food, Transport, Bills, Fun, Other) and a date.
The program can add, list, find, change and delete expenses, and it shows how much was spent in every category.

The same idea is built five times. Every milestone keeps what the earlier one could do and adds
the new things we learned during the semester: from one console file to a Web API with a database.

## Structure

```
evolution-portfolio/
├── ExpenseTracker.sln              <- one solution with all five projects
├── Milestone01_BasicConsole/       <- one class with a menu, a List and a JSON file
├── Milestone02_OOP/                <- classes, constructors, encapsulation
├── Milestone03_LayeredConsole/     <- layers, users, login, owner-specific data
├── Milestone04_Database/           <- SQLite database with Dapper
├── Milestone05_WebAPI/             <- ASP.NET Core Web API with Swagger
├── FinalProject/                   <- Assignment 2: EF Core + SQL Server + JWT (see FinalProject/README.md)
└── README.md
```

Every milestone is a separate, runnable project. The git history also has one commit for every
class and method, and a tag for every milestone (`milestone-01` … `milestone-05`).

## Requirements

- .NET 10 SDK (`dotnet --version` should show 10.x)
- a Visual Studio version that supports .NET 10, Visual Studio Code with the C# Dev Kit, or only the terminal
- No database server is needed. SQLite saves the database in one file.

Open `ExpenseTracker.sln` in Visual Studio to see all milestones, or use the terminal commands below.

---

## Milestone 01 – Basic Console Application

**Folder:** `Milestone01_BasicConsole`

**What it shows**

| Requirement | Where |
|---|---|
| console menu | `Program.ShowMenu` and the `while` loop in `Program.Main` |
| variables and basic types | `int`, `decimal`, `string`, `bool`, `DateTime` in `Program.cs` |
| conditions | `if / else if` in `Main`, checks in `ReadAmount`, `DeleteExpense` |
| loops | `while` (menu, input), `for` (`ListExpenses`, `DeleteExpense`), `foreach` (`FindExpenses`, `ShowTotal`) |
| methods | `AddExpense`, `ListExpenses`, `FindExpenses`, `DeleteExpense`, `ShowTotal`, `ReadText`, … |
| collections | `List<Expense> expenses` |
| Add / List / Find / Delete | menu items 1–4 |
| JSON file persistence | `SaveToFile` / `LoadFromFile` with `System.Text.Json`, file `expenses.json` |

All code is in one class (`Program`). `Expense` is only a small "bag of data" with public properties,
so the list can be saved to JSON. The category is just a text that the user types.

**Run**

```
cd Milestone01_BasicConsole
dotnet run
```

---

## Milestone 02 – OOP and Persistence

**Folder:** `Milestone02_OOP`

**What changed from Milestone 01 and why**

| Milestone 01 | Milestone 02 | Why |
|---|---|---|
| everything in `Program` | `Expense`, `Category`, `ExpenseBook`, `JsonFileStorage`, `ExpenseData` | each class has one job, the code is easier to read |
| `Expense` has public setters, anybody can put a wrong amount | private setters + constructor + `Update` method that check the rules | **encapsulation**: an `Expense` can never have an empty title or an amount ≤ 0 |
| category is a free text ("food", "Food", "fod" are different) | `Category` class with an id, the expense keeps `CategoryId` | **clearer domain model**, no spelling mistakes, ready for a relation later |
| list is a public static field | `ExpenseBook` keeps the lists `private` and gives copies | nobody can change the list without the methods |
| JSON code inside `Program` | `JsonFileStorage` class | the rest of the program does not care how data is saved |
| – | Edit expense, totals per category | new features that were easy with the new model |

**Backend concepts added:** classes, objects, properties, constructors, encapsulation, `override ToString()`,
exceptions for invalid data (`ArgumentException`), namespaces and folders.

**JSON note:** the `Expense` and `Category` classes have private setters. `System.Text.Json` can still read them,
because each class has only one public constructor and its parameter names match the property names
([Microsoft docs – immutable types](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/immutability)).

**Run**

```
cd Milestone02_OOP
dotnet run
```

---

## Milestone 03 – Layered Multi-user Console Application

**Folder:** `Milestone03_LayeredConsole`

**Layers**

```
Presentation  (AuthMenu, ExpenseMenu, ConsoleInput)      <- only reads and prints
      |
Services      (UserService, ExpenseService, PasswordHasher, ValidationException)   <- rules
      |
Repositories  (IUserRepository, IExpenseRepository, ICategoryRepository
               + Json...Repository classes)              <- saving and reading data
      |
JSON files    (users.json, expenses.json, categories.json)
```

`Program.Main` creates the objects of every layer and connects them.
The menus never use the repositories directly, they always go through a service.

**What changed from Milestone 02 and why**

| Change | Why |
|---|---|
| code split into presentation / service / repository layers | every layer can change without breaking the others (this is used in Milestone 04) |
| repository **interfaces** (`IExpenseRepository` …) | the services only know the interface, not the JSON file. In Milestone 04 we only swap the class |
| **users**: `User` model, `UserService.Register / Login / Logout` | more people can use the same program |
| **current user**: `UserService.CurrentUser` | the program remembers who is logged in |
| **owner-specific data**: `Expense.UserId`, `ExpenseService.GetMyExpense` checks the owner | a user can only see, edit and delete their own expenses. Somebody else's expense is "not found" |
| **validation rules** moved to `ExpenseService.Validate` and `UserService.Register` | some rules need other data (does the category exist? is the username free?), so they belong in the service. The models became simple data classes again |
| passwords are saved as a **hash** (PBKDF2-SHA256, 600 000 iterations, random salt per user) | the real password is never saved. Settings follow the OWASP Password Storage Cheat Sheet |

**Validation rules**

- username: 3–20 letters or digits, must be free (big and small letters do not matter)
- password: at least 6 characters
- expense title: not empty, at most 100 characters
- amount: bigger than 0 and not bigger than 1 000 000
- date: not in the future
- category: must exist

**Run**

```
cd Milestone03_LayeredConsole
dotnet run
```

Register a user (menu 1), log in (menu 2), then use the expense menu. Choose 9 to log out.

---

## Milestone 04 – Database Application

**Folder:** `Milestone04_Database`

**What changed from Milestone 03 and why**

| Change | Why |
|---|---|
| JSON files → **SQLite** database file `expenses.db` | a real relational database: relations, constraints, SQL queries, no need to read the whole file every time |
| `Json...Repository` → `Sqlite...Repository` with **Dapper** | Dapper runs our SQL and turns the rows into C# objects |
| presentation layer: **not changed** | because of the layers from Milestone 03 |
| `Program`: creates `SqliteXxxRepository` instead of `JsonXxxRepository` | the only change needed to swap the data storage |
| search and totals are now done in SQL (`LIKE`, `JOIN`, `GROUP BY`) | the database does the work instead of C# loops |
| `CategoryTotal` moved from Services to Models | the repository now returns it, and a repository should not depend on the service layer |

**Database design** (`Database/schema.sql`)

```
Users (Id PK, Username UNIQUE, PasswordHash, PasswordSalt)
   1
   |
   | has many
   *
Expenses (Id PK, UserId FK -> Users.Id, CategoryId FK -> Categories.Id, Title, Amount, Date)
   *
   |
   | belongs to
   1
Categories (Id PK, Name UNIQUE)
```

- **Relationships:** `Users 1 — * Expenses` and `Categories 1 — * Expenses` (foreign keys).
  When a user is deleted, the user's expenses are deleted too (`ON DELETE CASCADE`).
- **Foreign keys are turned on** with `Foreign Keys=True` in the connection string, because SQLite has them
  off by default ([SQLite docs](https://www.sqlite.org/foreignkeys.html),
  [Microsoft.Data.Sqlite connection strings](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/connection-strings)).
- **Constraints:** `PRIMARY KEY`, `NOT NULL`, `UNIQUE`, `COLLATE NOCASE` on the username.
- **Index** `IX_Expenses_UserId`, because almost every query looks for the expenses of one user.
- **Types:** `Amount` is `TEXT` and `Date` is `TEXT`, because Microsoft.Data.Sqlite saves `decimal` and `DateTime`
  as text (`REAL` would lose precision for money)
  ([Microsoft docs – data types](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/types)).
- **New ids** come back with `INSERT … RETURNING Id` (SQLite 3.35+).
- The default categories are added with `INSERT OR IGNORE`.

**SQL used by the program** (`Repositories/Sqlite*.cs`, the same queries are in `Database/queries.sql`)

| Operation | SQL |
|---|---|
| list my expenses | `SELECT … FROM Expenses WHERE UserId = @UserId ORDER BY Date DESC` |
| search | `… WHERE UserId = @UserId AND Title LIKE @Pattern` |
| totals per category | `LEFT JOIN Expenses … GROUP BY c.Id, c.Name` with `COUNT` and `SUM` |
| add | `INSERT INTO Expenses (…) VALUES (…) RETURNING Id` |
| change | `UPDATE Expenses SET … WHERE Id = @Id` |
| delete | `DELETE FROM Expenses WHERE Id = @Id` |

All values are sent as **parameters** (`@UserId`, `@Title` …), never glued into the SQL text,
so SQL injection is not possible.

**Run**

```
cd Milestone04_Database
dotnet run
```

The file `expenses.db` is created in the folder where you run the program. To look inside:

```
sqlite3 expenses.db < Database/queries.sql
```

---

## Milestone 05 – Basic Web API

**Folder:** `Milestone05_WebAPI`

**What changed from Milestone 04 and why**

| Change | Why |
|---|---|
| console menus → **ASP.NET Core Web API** with controllers | other programs (a website, a mobile app) can use the expense tracker over HTTP |
| Models, Database, Repositories: **copied from Milestone 04 without changes** | the data layer did not need to change |
| `UserService` has no `CurrentUser` / `Logout` any more | a Web API does not remember anything between requests (it is stateless). Every request says which user it is about: `/api/users/{userId}/expenses` |
| `ExpenseService` methods get the `userId` as a parameter | same reason, the owner check stays in the service |
| **DTOs** (`ExpenseRequest`, `ExpenseResponse`, `RegisterRequest`, `LoginRequest`, `UserResponse`) | the API decides exactly what comes in and what goes out. For example the password hash is never sent, and the response also has the category name |
| **validation** with attributes (`[Required]`, `[StringLength]`, `[Range]`) on the DTOs + the service rules | `[ApiController]` answers `400 Bad Request` automatically when an attribute rule is broken. Rules that need the database (category exists, date not in the future) still come from the service and are returned as `400` too |
| **dependency injection** in `Program.cs` | ASP.NET Core creates the repositories and services and gives them to the controllers |
| **Swagger UI / OpenAPI** | the API describes itself, and you can try every endpoint in the browser |

**Endpoints**

| Method | Address | Result |
|---|---|---|
| POST | `/api/users/register` | 201 Created, 400 Bad Request, 409 Conflict (username taken) |
| POST | `/api/users/login` | 200 OK, 401 Unauthorized |
| GET | `/api/users/{id}` | 200 OK, 404 Not Found |
| GET | `/api/categories` | 200 OK |
| GET | `/api/users/{userId}/expenses?search=text` | 200 OK, 404 Not Found (no such user) |
| GET | `/api/users/{userId}/expenses/{id}` | 200 OK, 404 Not Found |
| GET | `/api/users/{userId}/expenses/totals` | 200 OK, 404 Not Found |
| POST | `/api/users/{userId}/expenses` | 201 Created (with `Location` header), 400 Bad Request, 404 Not Found |
| PUT | `/api/users/{userId}/expenses/{id}` | 200 OK, 400 Bad Request, 404 Not Found |
| DELETE | `/api/users/{userId}/expenses/{id}` | 204 No Content, 404 Not Found |

An expense of another user gives `404 Not Found`, the same as an expense that does not exist.

Example body for POST and PUT:

```json
{
  "title": "Lunch",
  "amount": 8.40,
  "categoryId": 1,
  "date": "2026-12-10"
}
```

**Swagger:** .NET 9 and newer templates do not include Swagger UI any more. They make the OpenAPI document
(`/openapi/v1.json`) with `Microsoft.AspNetCore.OpenApi`. We added the `Swashbuckle.AspNetCore.SwaggerUI`
package to show that document at `/swagger`, as described in the Microsoft docs
([Use the generated OpenAPI documents](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/using-openapi-documents?view=aspnetcore-10.0)).

**Run**

```
cd Milestone05_WebAPI
dotnet run --launch-profile http
```

Then open <http://localhost:5191/swagger> in the browser.
In Visual Studio just press F5 and the Swagger page opens by itself.
`Milestone05_WebAPI.http` has ready example requests for Visual Studio / VS Code.

**Known limit:** the API trusts the `userId` in the address. A real app would use a login token (for example JWT)
so that the server knows who is calling. That would be the next milestone.

---

## Summary of the evolution

| | M01 | M02 | M03 | M04 | M05 |
|---|---|---|---|---|---|
| User interface | console | console | console, two menus | console, two menus | HTTP / Swagger |
| Code structure | one class | classes | 3 layers + interfaces | 3 layers + interfaces | controllers + services + repositories |
| Data storage | 1 JSON file | 1 JSON file | 3 JSON files | SQLite + Dapper | SQLite + Dapper |
| Category | free text | `Category` class | `Category` model | `Categories` table + FK | `Categories` table + FK |
| Users | – | – | register / login / logout | same, in `Users` table | register / login endpoints |
| Owner-specific data | – | – | yes (`UserId`) | yes (FK `UserId`) | yes (`/api/users/{userId}/…`) |
| Validation | input loops | constructor checks | service rules | service rules | DTO attributes + service rules |
| Search / totals | C# loops | C# loops | C# loops | SQL `LIKE`, `JOIN`, `GROUP BY` | same SQL |

**Backend concepts added over time:** methods → classes and encapsulation → layers, interfaces,
services, validation, authentication with password hashing, current user → repositories for a database →
HTTP endpoints, DTOs, status codes, dependency injection, OpenAPI.

**Database concepts added over time:** a JSON file → several JSON files with ids that point to each other
(`UserId`, `CategoryId`) → real tables, primary keys, foreign keys, `UNIQUE`, an index, parameters,
`JOIN`, `GROUP BY`, `LIKE`, `RETURNING`.

## Documentation used

- System.Text.Json: [serialize](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/how-to),
  [deserialize](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/deserialization),
  [immutable types](https://learn.microsoft.com/en-us/dotnet/standard/serialization/system-text-json/immutability)
- Passwords: [Rfc2898DeriveBytes.Pbkdf2](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.rfc2898derivebytes.pbkdf2),
  [RandomNumberGenerator.GetBytes](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.randomnumbergenerator.getbytes),
  [CryptographicOperations.FixedTimeEquals](https://learn.microsoft.com/en-us/dotnet/api/system.security.cryptography.cryptographicoperations.fixedtimeequals),
  [OWASP Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- SQLite: [Microsoft.Data.Sqlite overview](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/),
  [connection strings](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/connection-strings),
  [data types](https://learn.microsoft.com/en-us/dotnet/standard/data/sqlite/types),
  [foreign keys](https://www.sqlite.org/foreignkeys.html), [RETURNING](https://www.sqlite.org/lang_returning.html)
- Dapper: [README](https://github.com/DapperLib/Dapper)
- ASP.NET Core: [Web API tutorial](https://learn.microsoft.com/en-us/aspnet/core/tutorials/first-web-api?view=aspnetcore-10.0),
  [model validation](https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation?view=aspnetcore-10.0),
  [action return types](https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types?view=aspnetcore-10.0),
  [OpenAPI overview](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/overview?view=aspnetcore-10.0),
  [Swagger UI](https://learn.microsoft.com/en-us/aspnet/core/fundamentals/openapi/using-openapi-documents?view=aspnetcore-10.0)
