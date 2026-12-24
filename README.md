# NorthwindBackend

[![CI](https://github.com/murat-tokac/NorthwindBackend/actions/workflows/ci.yml/badge.svg)](https://github.com/murat-tokac/NorthwindBackend/actions/workflows/ci.yml)

A layered ASP.NET Core Web API on top of the classic Northwind database. I built it during my
summer 2026 internship to learn layered architecture, dependency injection and JWT authentication.

## Architecture

```
WebAPI  ->  Business  ->  DataAccess  ->  Entities
                 \____________|____________/
                            Core
```

| Project | Responsibility |
|---|---|
| `WebAPI` | Controllers, JWT bearer setup, application startup |
| `Business` | Services such as `ProductManager` and `AuthManager`, Autofac module |
| `DataAccess` | EF Core `NorthwindContext` and one repository per entity |
| `Entities` | `Product`, `Category` and the login/register DTOs |
| `Core` | Reusable parts: generic EF repository, `Result` types, hashing, JWT helper |
| `WebAPI.Tests` | xUnit tests that call the API over HTTP |

## What it covers

- Generic repository pattern with Entity Framework Core
- `IResult` / `IDataResult<T>` return types instead of exceptions for expected failures
- Dependency injection with Autofac
- Password hashing with PBKDF2 and a random salt per user
- Request validation on registration and products
- Login and registration that return a JWT, with role claims read from the database

## Endpoints

| Method | Route | Notes |
|---|---|---|
| POST | `/api/auth/register` | Creates a user, returns a token |
| POST | `/api/auth/login` | Returns a token |
| GET | `/api/products/getall` | Requires the `Product.List` role |
| GET | `/api/products/getlistbycategory?categoryId=1` | |
| GET | `/api/products/getById?productId=1` | 404 if it does not exist |
| POST | `/api/products/add` | Requires the `Product.Add` role |
| POST | `/api/products/update` | Requires the `Product.Update` role |
| POST | `/api/products/delete` | Requires the `Product.Delete` role |
| GET | `/api/categories/getall` | |

## Running it

Requirements: .NET 10 SDK and SQL Server LocalDB.

1. Run `SQLQuery1.sql` to create the Northwind database.
   **It drops an existing database named `Northwind` first.**
2. Create the authentication tables, which the Northwind script does not include:

   ```sql
   USE Northwind;
   CREATE TABLE Users (
       Id INT IDENTITY PRIMARY KEY,
       FirstName NVARCHAR(50) NOT NULL,
       LastName NVARCHAR(50) NOT NULL,
       Email NVARCHAR(100) NOT NULL,
       PasswordSalt VARBINARY(500) NOT NULL,
       PasswordHash VARBINARY(500) NOT NULL,
       Status BIT NOT NULL
   );
   CREATE TABLE OperationClaims (
       Id INT IDENTITY PRIMARY KEY,
       Name NVARCHAR(250) NOT NULL
   );
   CREATE TABLE UserOperationClaims (
       Id INT IDENTITY PRIMARY KEY,
       UserId INT NOT NULL,
       OperationClaimId INT NOT NULL
   );
   ```

3. Start the API:

   ```
   dotnet run --project WebAPI
   ```

New users have no roles. To try the protected endpoints, add a role and log in again:

```sql
INSERT INTO OperationClaims (Name) VALUES ('Product.List'), ('Product.Add'), ('Product.Update'), ('Product.Delete');
INSERT INTO UserOperationClaims (UserId, OperationClaimId) SELECT 1, Id FROM OperationClaims;
```

The signing key in `appsettings.json` is a placeholder for local use. Replace it before running the
API anywhere else.

## Tests

```
dotnet test
```

The tests start the real API with routing, validation and JWT checks. Only the repositories are replaced
with in-memory ones, so no database is needed. They cover login, registration, the role of every product
write endpoint and product validation. The EF Core queries themselves are not covered.

## Possible next steps

- Move the connection string to configuration and inject the `DbContext`
- Tests that run against a real SQL Server
