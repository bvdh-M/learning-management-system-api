# Learning Management System (LMS)

An actively developed ASP.NET Core Web API for a Learning Management System. This portfolio project focuses on role-based course management, secure cookie authentication, and relational data modeling with PostgreSQL.

## Project summary

Designed and implemented an LMS backend with ASP.NET Core Identity, antiforgery protection for cookie-authenticated writes, Admin/Instructor authorization, and an Entity Framework Core service layer. Admins can assign courses to verified Instructors; Instructors manage their own courses.

## Current features

- **Authentication:** user registration, cookie-based login/logout, and CSRF token issuance and validation for state-changing requests.
- **Role provisioning:** operator-run command-line workflows assign Admin or Instructor roles; public registration does not grant privileged roles.
- **Categories:** public list/detail endpoints and Admin-only create, update, and delete operations.
- **Courses:** public list/detail endpoints; Admins can assign a course to an Instructor, while Instructor-created courses are assigned to the signed-in Instructor.
- **Course access rules:** Admins can manage all courses; Instructors can update or delete only their assigned courses.
- **Instructor directory:** Admin-only endpoint lists Instructor accounts available for course assignment.
- **Deletion safeguards:** course deletion is blocked when modules, enrollments, or ratings reference the course. EF Core migrations configure the corresponding database relationships to restrict deletion.
- **API errors:** middleware returns Problem Details responses for handled errors and logs unexpected exceptions.

## API overview

| Area | Endpoint | Access |
|---|---|---|
| Auth | `POST /api/auth/register` | Public |
| Auth | `GET /api/auth/csrf-token` | Public |
| Auth | `POST /api/auth/login` | Public; CSRF token required |
| Auth | `POST /api/auth/logout` | Signed-in user; CSRF token required |
| Categories | `GET /api/categories`, `GET /api/categories/{id}` | Public |
| Categories | `POST /api/categories`, `PUT /api/categories/{id}`, `DELETE /api/categories/{id}` | Admin; CSRF token required |
| Courses | `GET /api/courses`, `GET /api/courses/{id}` | Public |
| Courses | `POST /api/courses` | Admin or Instructor; CSRF token required |
| Courses | `PUT /api/courses/{id}`, `DELETE /api/courses/{id}` | Admin or owning Instructor; CSRF token required |
| Instructors | `GET /api/instructors/course-assignment-options` | Admin |

The CSRF request token is sent in the `X-CSRF-TOKEN` header along with the antiforgery cookie.

## Technology

- C# and ASP.NET Core Web API (`net7.0`)
- ASP.NET Core Identity with cookie authentication and role authorization
- Entity Framework Core 7 and PostgreSQL (Npgsql)
- Swagger/OpenAPI in the Development environment

## Run locally

### Prerequisites

- .NET 7 SDK
- PostgreSQL
- EF Core command-line tools (`dotnet-ef`) for applying migrations

> .NET 7 is out of support. This project is a work in progress and should not be deployed as a production service until it is upgraded and its security and operational requirements are completed.

### Setup

From the repository root, configure the database connection using .NET User Secrets. Replace the sample values with your local PostgreSQL settings; do not commit credentials.

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=lms;Username=YOUR_DB_USER;Password=YOUR_DB_PASSWORD" --project LMS/LMS.csproj
dotnet ef database update --project LMS/LMS.csproj --startup-project LMS/LMS.csproj
dotnet run --project LMS/LMS.csproj
```

In Development, open the Swagger UI URL printed by the application.

### Provision an initial role

Register the account first, then run one of these trusted, interactive commands from the repository root:

```bash
dotnet run --project LMS/LMS.csproj --launch-profile https -- --provision-admin registered-email@example.com
dotnet run --project LMS/LMS.csproj --launch-profile https -- --provision-instructor registered-email@example.com
```

Confirm the prompt in the terminal. The command assigns a role to an existing account; it does not set or reveal that account's password. Sign in again after provisioning so the authentication cookie receives the updated role claim.

## Architecture

- `Controllers/` — HTTP routing, authorization, CSRF checks, and status-code mapping.
- `Dtos/` — API request and response contracts.
- `Services/` — application logic, EF Core data access, and entity-to-DTO mapping.
- `Models/` and `Data/` — domain entities, Identity-backed DbContext, and relational configuration.
- `Migrations/` — versioned database schema changes.
- `Middleware/` — centralized API exception handling.

## Verification and next steps

The project has been built successfully during development, and key authentication, authorization, instructor listing, and course creation flows have been manually exercised. Course update/delete behavior and the Instructor ownership edge case still need end-to-end verification. Automated tests, email confirmation, password recovery, rate limiting, and additional production hardening remain planned work.

## Development workflow

Keep Git history reviewable with small commits for focused changes. A practical daily loop is:

1. Check `git status` and review `git diff`.
2. Build and manually test the behavior changed that day.
3. Stage only the intended files and review the staged diff for secrets.
4. Commit with a clear message, for example `feat: add instructor course assignment`.
5. Push to a remote only after confirming the repository contains no credentials, local configuration, or private data.

Never commit passwords, database credentials, authentication cookies, CSRF tokens, or real user data. Use .NET User Secrets for local credentials.
