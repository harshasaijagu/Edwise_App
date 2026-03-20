# EdWise API (Backend)

Backend API for the EdWise MVP using ASP.NET Core, EF Core, PostgreSQL, Identity, and JWT authentication.

## Stack

- ASP.NET Core 8 Web API
- Entity Framework Core
- PostgreSQL
- ASP.NET Core Identity
- JWT Bearer Auth
- Swagger/OpenAPI

## Implemented Features

- Auth
  - Register (`Student` role by default)
  - Login (JWT token with role claims)
  - Current user endpoint
- Courses
  - Public course catalog read
  - Admin-only create/update/delete
- Course Offerings (Term-Based)
  - Admin create/update/delete offerings per course (`Spring/Summer/Fall + Year`)
  - Per-offering seat capacity and enrollment-open flag
- Enrollments
  - Student enroll by offering
  - Capacity validation (returns `Class is full.` when limit reached)
  - Student unenroll (marks enrollment as `Dropped`)
  - Student get own courses with `status=active|completed|all`
- Enrollment lifecycle
  - Auto-mark `Active` enrollments as `Completed` after offering end date
- Admin enrollment visibility
  - View enrolled students by course offering with `status` filter
- Startup role seeding (`Student`, `Admin`)
- Optional admin user seeding from config
- CORS for Vue frontend (`http://localhost:5173`)

## Project Structure

```text
EdWise.Api
  Controllers
    AuthController.cs
    CoursesController.cs
    EnrollmentsController.cs
  Data
    AppDbContext.cs
  Domain
    Entities
      ApplicationUser.cs
      Course.cs
      CourseOffering.cs
      TermType.cs
      EnrollmentStatus.cs
      Enrollment.cs
  Dtos
    Auth
    Courses
    Enrollments
  Services
    JwtOptions.cs
    TokenService.cs
  Migrations
  Program.cs
  appsettings.json
  EdWise.Api.http
```

## Configuration

Key settings in `appsettings.json`:

- `ConnectionStrings:EdWiseDb`
- `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience`, `Jwt:ExpiresMinutes`
- `AdminSeed:Email`, `AdminSeed:Password` (optional)

Example:

```json
{
  "ConnectionStrings": {
    "EdWiseDb": "Host=localhost;Port=5432;Database=EdWiseDb;Username=harshasaijagu;Password=postgres"
  },
  "Jwt": {
    "Key": "ThisIsADevOnlySuperSecretKeyChangeInProduction12345",
    "Issuer": "EdWise.Api",
    "Audience": "EdWise.Ui",
    "ExpiresMinutes": 60
  },
  "AdminSeed": {
    "Email": "",
    "Password": ""
  }
}
```

For production, move secrets (DB credentials/JWT key) to environment variables or a secret manager.

## Database Notes

Uses EF Core migrations with Identity + domain tables:

- Identity tables (`AspNetUsers`, `AspNetRoles`, etc.)
- `Courses`
- `CourseOfferings`
- `Enrollments`

Important constraint:

- Unique index on `(UserId, CourseOfferingId)` to prevent duplicate enrollments per offering.
- Unique index on `(CourseId, Term, Year)` for offerings.

## Run Locally

From repository root:

```bash
dotnet run --project EdWise.Api/EdWise.Api.csproj
```

Default local URL:

- `http://localhost:5207`

Swagger UI:

- `http://localhost:5207/swagger/index.html`

## Migrations

Create migration:

```bash
dotnet tool run dotnet-ef migrations add <MigrationName> --project EdWise.Api/EdWise.Api.csproj --startup-project EdWise.Api/EdWise.Api.csproj
```

Apply migration:

```bash
dotnet tool run dotnet-ef database update --project EdWise.Api/EdWise.Api.csproj --startup-project EdWise.Api/EdWise.Api.csproj
```

## Auth & Roles

Roles:

- `Student`
- `Admin`

JWT token is returned from `POST /api/auth/login`.

Use it in protected endpoints as:

```http
Authorization: Bearer <jwt_token>
```

## API Endpoints

### Auth

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/me` (authorized)

### Courses

- `GET /api/courses` (public)
- `GET /api/courses/{id}` (public)
- `POST /api/courses` (admin)
- `PUT /api/courses/{id}` (admin)
- `DELETE /api/courses/{id}` (admin)
- `POST /api/courses/{id}/offerings` (admin)
- `PUT /api/courses/{id}/offerings/{offeringId}` (admin)
- `DELETE /api/courses/{id}/offerings/{offeringId}` (admin)
- `GET /api/courses/{id}/enrollments?courseOfferingId=&status=active|completed|all` (admin)

### Enrollments

- `POST /api/enrollments` (student)
- `DELETE /api/enrollments/{courseOfferingId}` (student)
- `GET /api/enrollments/my-courses?status=active|completed|all` (student)

## Manual API Testing

Use `EdWise.Api/EdWise.Api.http` for quick request testing in Cursor/VS Code REST client.

Recommended order:

1. Register student
2. Login student and copy token
3. Login admin and copy token
4. Create course as admin
5. Create offering as admin (term/year/capacity)
6. Enroll as student by `courseOfferingId`
7. Check my-courses by status
8. Verify admin enrollment view and class-full behavior
