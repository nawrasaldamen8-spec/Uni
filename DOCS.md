# Uni — Backend Documentation

A concise reference for the completed `Uni` backend (`net10.0`, Clean Architecture, lightweight DDD, MediatR, EF Core + PostgreSQL, Minimal APIs, Cookie Auth).

---

## Status

| Layer | Status | Summary |
|---|---|---|
| `Uni.Domain` | Complete | Entities, Enums, `Result` Pattern (no HTTP codes), Errors, `UserNumberGenerator` |
| `Uni.Application` | Complete | `IApplicationDbContext`, 11 Commands, 10 Queries, DTOs, mapping extensions, DI setup |
| `Uni.Infrastructure` | Complete | `ApplicationDbContext`, 5 EF Core configurations, 2 migrations (incl. seed data), DI setup |
| `Uni.Api` | Complete | 6 Minimal API endpoint groups, Cookie Auth, CORS, Swagger/OpenAPI, `Result` → ProblemDetails |
| Frontend UI | Next | Ready to connect against `/api` |

---

## 1. Local Setup & Running

### Prerequisites
- .NET 10 SDK
- PostgreSQL (default port `5432`)
- `dotnet-ef` tool

### Database Connection String
The app reads `ConnectionStrings:DefaultConnection` (via `IConfiguration`). Set it as a **User Environment Variable** so credentials stay out of Git:

```powershell
$conn = "Host=localhost;Port=5432;Database=UniDb;Username=postgres;Password=<YOUR_PASSWORD>"
[Environment]::SetEnvironmentVariable("ConnectionStrings__DefaultConnection", $conn, "User")
$env:ConnectionStrings__DefaultConnection = $conn
```

*(Restart any already-open terminal or IDE so it picks up the User environment variable.)*

### Apply Migrations
```powershell
dotnet ef database update --project Uni.Infrastructure --startup-project Uni.Api
```

### Run the API
```powershell
dotnet run --project Uni.Api --launch-profile http
```
- **HTTP:** `http://localhost:5087`
- **HTTPS (`--launch-profile https`):** `https://localhost:7004` (and `http://localhost:5087`)
- **Swagger UI (Development):** `/swagger`

### Seeded Data
- **Departments (4):** `Computer Science`, `Software Engineering`, `Information Technology`, `Cyber Security`
- **Admin Account:**
  - `UserNumber`: `ADM2600101`
  - `Password`: `Admin123`

---

## 2. Domain Model & Rules

### Entities
- **`BaseEntity`** (`Id: Guid = Guid.NewGuid()`, `CreatedAt: DateTime = DateTime.UtcNow`): inherited by `Department`, `Course`, `User`, and `Section`.
- **`Department`**: `Id`, `CreatedAt`, `Name` (unique, max 100).
- **`Course`**: `Id`, `CreatedAt`, `Name` (unique, max 150), `DepartmentId`.
- **`User`**: `Id`, `CreatedAt`, `UserNumber` (unique, max 20), `Name` (max 100), `Role`, `Password` (plain text for demo scope, max 200), `DepartmentId`.
- **`Section`**: `Id`, `CreatedAt`, `SectionNum` (unique per `CourseId`), `Capacity` (fixed at `10` via `Section.MaxCapacity`), `StartTime`, `EndTime`, `Days`, `CourseId`, `InstructorId`.
  - Helpers: `HasTimeConflictWith(Section other)` and `IsFull(int currentEnrolledCount)`.
- **`Enrollment`** (composite PK `(SectionId, StudentId)`, no `BaseEntity`): `StudentId`, `SectionId`, `State`, `Grade?` (`decimal(5,2)`), `EnrolledAt`.
  - Helpers: `ChangeState(EnrollmentState newState)` (blocks `Completed -> Dropped` and `Dropped -> Completed`) and `AssignGrade(decimal grade)` (`0..100`, blocked when `Dropped`).

### Enums
- `UserRole`: `Admin = 0`, `Student = 1`, `Instructor = 2`
- `SectionDays`: `SunMon = 0`, `TueWed = 1`
- `EnrollmentState`: `Enrolled = 0`, `Completed = 1`, `Dropped = 2`

### Number Generation
- **`UserNumber`** (`Uni.Domain/Services/UserNumberGenerator.cs`): `{prefix}{yy}{sequence:D3}{random10..99}`
  - `Student`: `STU2600147`
  - `Instructor`: `INS2600183`
  - `Admin`: `ADM2600129`
  - Registration only allows `Student` and `Instructor`.
- **`SectionNum`**: auto-incremented per course in `CreateSectionCommandHandler` (`1` if none exist, otherwise `max + 1`).

### Error Handling & Result Pattern
- Domain uses `Result`, `Result<TValue>`, `Error`, and `ErrorType` (`Failure`, `Validation`, `NotFound`, `Conflict`, `Unauthorized`) — no HTTP status codes inside `Uni.Domain`.
- `Uni.Api/Extensions/ResultExtensions.cs` maps `ErrorType` to HTTP ProblemDetails (`400`, `401`, `404`, `409`, `500`) with an extra `code` field containing `error.Code`.

---

## 3. API Endpoints Reference (`/api`)

Authentication uses **ASP.NET Core Cookie Authentication** (no Identity, JWT, or refresh tokens).  
Unauthenticated/unauthorized API requests return `401` / `403` instead of redirects.

### Auth (`/api/auth`)
| Method | Route | Auth | Body / Params | Response |
|---|---|---|---|---|
| `POST` | `/api/auth/register` | Public | `{ password, name, role, departmentId }` | `201 Created` `RegisterUserResponseDto` |
| `POST` | `/api/auth/login` | Public | `{ userNumber, password }` | `200 OK` `LoginResponseDto` (+ auth cookie) |
| `POST` | `/api/auth/logout` | Any auth | — | `204 No Content` (clears cookie) |
| `PUT` | `/api/auth/password` | Any auth | `{ newPassword }` | `204 No Content` |
| `GET` | `/api/auth/me` | Any auth | — | `200 OK` `{ userId, name, role, userNumber }` |

*(Password validation: 6–12 characters.)*

### Departments (`/api/departments`)
| Method | Route | Auth | Body / Params | Response |
|---|---|---|---|---|
| `GET` | `/api/departments` | Public | — | `200 OK` `List<DepartmentDto>` |
| `POST` | `/api/departments` | `Admin` | `{ name }` | `201 Created` `DepartmentDto` |

### Users (`/api/users`)
| Method | Route | Auth | Query Params | Response |
|---|---|---|---|---|
| `GET` | `/api/users` | `Admin` | `departmentId?`, `role?`, `search?` | `200 OK` `List<UserListItemDto>` |
| `GET` | `/api/users/instructors` | `Admin` | `departmentId?` | `200 OK` `List<InstructorLookupDto>` |
| `GET` | `/api/users/admin/profile` | `Admin` | — | `200 OK` `UserProfileHeaderDto` |
| `GET` | `/api/users/instructor/profile` | `Instructor` | — | `200 OK` `InstructorProfileDto` |
| `GET` | `/api/users/student/profile` | `Student` | — | `200 OK` `StudentProfileDto` |
| `GET` | `/api/users/student/grades` | `Student` | — | `200 OK` `StudentGradesSummaryDto` |
| `GET` | `/api/users/student/schedule` | `Student` | — | `200 OK` `List<ScheduleItemDto>` |

### Courses (`/api/courses`)
| Method | Route | Auth | Body / Query Params | Response |
|---|---|---|---|---|
| `GET` | `/api/courses` | `Admin`, `Student` | `search?`, `departmentId?` | `200 OK` `List<CourseWithSectionsDto>` |
| `POST` | `/api/courses` | `Admin` | `{ name, departmentId }` | `201 Created` `CourseDto` |

### Sections (`/api/sections`)
| Method | Route | Auth | Body / Route Params | Response |
|---|---|---|---|---|
| `POST` | `/api/sections` | `Admin` | `{ startTime, endTime, days, courseId, instructorId }` | `201 Created` `CreateSectionResponseDto` |
| `DELETE` | `/api/sections/{sectionId}` | `Admin` | `sectionId` | `204 No Content` |
| `GET` | `/api/sections/{sectionId}/students` | `Instructor` | `sectionId` | `200 OK` `List<SectionStudentDto>` |

*(Creating a section checks instructor role and schedule conflicts; deleting fails if any enrollment record exists for that section.)*

### Enrollments (`/api/enrollments`)
| Method | Route | Auth | Body / Route Params | Response |
|---|---|---|---|---|
| `POST` | `/api/enrollments` | `Student` | `{ sectionId }` | `204 No Content` |
| `PUT` | `/api/enrollments/{sectionId}/students/{studentId}/state` | `Instructor` | `{ state }` | `204 No Content` |
| `PUT` | `/api/enrollments/{sectionId}/students/{studentId}/grade` | `Instructor` | `{ grade }` | `204 No Content` |

*(Enrolling checks student role, duplicate enrollment, capacity `<= 10`, and student schedule conflicts. Active seat counts use `State == EnrollmentState.Enrolled`.)*

---

## 4. CORS & Frontend Integration

- `Cors:AllowedOrigins` is configured in `Uni.Api/appsettings.Development.json` (no trailing slash `/`):
  - `http://localhost:5173`
  - `https://localhost:5173`
  - `http://localhost:3000`
- CORS policy allows any header, any method, and credentials (`AllowCredentials()`).
- Middleware order in `Program.cs`: `UseCors()` -> `UseAuthentication()` -> `UseAuthorization()`.
- **Frontend requests must include credentials** so cookies are sent cross-origin:
  - `fetch`: `credentials: "include"`
  - `axios`: `withCredentials: true`
- When running a local `http://` frontend (e.g., Vite on `http://localhost:5173`), start the API with `--launch-profile http` (`http://localhost:5087`) to avoid HTTPS redirection interfering with CORS preflight requests.
