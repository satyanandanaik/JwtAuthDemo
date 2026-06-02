# JwtAuthDemo — JWT Auth + Clean Architecture + SQL Server

A small but realistic ASP.NET Core Web API that issues and validates **JWT**
tokens, stores users in **MS SQL Server** via **EF Core**, and is organised
using **Clean Architecture**.

## Clean Architecture layout

Dependencies point **inward** only (outer layers know inner layers, never the
reverse):

```
src/
  JwtAuthDemo.Domain          # Entities (User). No framework dependencies.
  JwtAuthDemo.Application      # Interfaces, DTOs, AuthService (business rules).
  JwtAuthDemo.Infrastructure   # EF Core DbContext, repository, password hasher,
                               #   JWT generator  (implements Application's interfaces).
  JwtAuthDemo.Api              # ASP.NET Core endpoints + DI composition root.
```

Why it matters: `Application` defines contracts like `IUserRepository`;
`Infrastructure` implements them with SQL Server. Swap the database without
touching business logic.

## Database

- Provider: **SQL Server** (`(localdb)\MSSQLLocalDB`) via EF Core.
- Connection string: `appsettings.json` → `ConnectionStrings:Default`.
- On startup the app calls `EnsureCreated()` and seeds two demo users.
  (For production, replace this with EF Core **migrations**.)

Demo users (seeded):

| Username | Password   | Role  |
|----------|------------|-------|
| `admin`  | `admin123` | Admin |
| `user`   | `user123`  | User  |

Passwords are stored as salted **PBKDF2** hashes (100k iterations) — never plain text.

## Run

```bash
cd JwtAuthDemo
dotnet run --project src/JwtAuthDemo.Api
```

URL: `http://localhost:5049`. The `JwtAuthDemo` database is created automatically.

## Endpoints

| Method | Route           | Auth                         |
|--------|-----------------|------------------------------|
| GET    | `/api/public`   | none                         |
| POST   | `/api/register` | none — creates a SQL user    |
| POST   | `/api/login`    | none — returns a JWT         |
| GET    | `/api/secure`   | any valid token              |
| GET    | `/api/admin`    | token with role `Admin`      |

Open `src/JwtAuthDemo.Api/JwtAuthDemo.Api.http` to click through the flow, or:

```bash
curl -X POST http://localhost:5049/api/login -H "Content-Type: application/json" -d "{\"username\":\"admin\",\"password\":\"admin123\"}"
curl http://localhost:5049/api/secure -H "Authorization: Bearer PASTE_TOKEN"
```

## Verified behaviour

- Register persists a new row in SQL Server (`Users` table).
- Duplicate username → `409`; wrong password → `401`.
- Valid token → `200`; `user` calling `/api/admin` → `403` (role enforced).

> The signing key in `appsettings.json` is for learning only — load it from a
> secret store / environment variable in real apps.
