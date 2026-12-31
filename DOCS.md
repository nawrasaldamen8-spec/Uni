# Uni — Domain & Application Guide

A brief guide to the `Uni.Domain` layer and the `Uni.Application` structure before implementing handlers and EF Core configurations.

## What's Done So Far
- **`Uni.Domain` (Complete):** Entities (`BaseEntity`, `Department`, `Course`, `User`, `Section`, `Enrollment`), Enums, `Result` Pattern (no HTTP codes), Errors, and `UserNumberGenerator`.
- **`Uni.Application` (Structure Ready — No Logic Yet):**
  - `IApplicationDbContext` empty interface.
  - 11 empty `Command` classes and 10 empty `Query` classes.
  - Response DTOs and single-entity mapping extensions under `Features/<Feature>/DTOs/`.
  - Project reference to `Uni.Domain` only (no NuGet packages added yet).
- **Not Started (Next Steps):** `EF Core` configurations & `ApplicationDbContext` in `Uni.Infrastructure`, MediatR handlers in `Uni.Application`, and Minimal APIs + Cookie Auth in `Uni.Api`.

---

## 1. `Uni.Domain` Layer

### Entities
- **`BaseEntity`** (`Id: Guid = Guid.NewGuid()`, `CreatedAt: DateTime = DateTime.UtcNow`): inherited by `User`, `Department`, `Course`, and `Section`.
- **`Department`**: `Id`, `CreatedAt`, `Name`.
- **`Course`**: `Id`, `CreatedAt`, `Name`, `DepartmentId`.
- **`User`**: `Id`, `CreatedAt`, `UserNumber`, `Name`, `Role`, `Password`, `DepartmentId`.
- **`Section`**: `Id`, `CreatedAt`, `SectionNum`, `Capacity` (fixed at `10` via `Section.MaxCapacity`), `StartTime`, `EndTime`, `Days`, `CourseId`, `InstructorId`.
  - Helpers: `HasTimeConflictWith(Section other)` and `IsFull(int currentEnrolledCount)`.
- **`Enrollment`** (standalone, does not inherit `BaseEntity`, composite key): `StudentId`, `SectionId`, `State`, `Grade?`, `EnrolledAt`.
  - Helpers: `ChangeState(EnrollmentState newState)` (blocks `Completed -> Dropped` and `Dropped -> Completed`) and `AssignGrade(decimal grade)` (`0..100`, blocked when `Dropped`).

### Enums
- `UserRole`: `Admin = 0`, `Student = 1`, `Instructor = 2`.
- `SectionDays`: `SunMon = 0`, `TueWed = 1`.
- `EnrollmentState`: `Enrolled = 0`, `Completed = 1`, `Dropped = 2`.

### Result Pattern (`Uni.Domain/Common`)
- `Error`, `ErrorType` (`Failure`, `Validation`, `NotFound`, `Conflict`, `Unauthorized`) — **no HTTP status codes inside the Domain**.
- `Result` and `Result<TValue>` with implicit conversions from `Error`.
- Domain errors are grouped under `Uni.Domain/Errors/` (`UserErrors`, `DepartmentErrors`, `CourseErrors`, `SectionErrors`, `EnrollmentErrors`).

### `UserNumber` Generation (`Uni.Domain/Services/UserNumberGenerator.cs`)
- Format: `{prefix}{yy}{sequence:D3}{random10..99}`
  - `Student`: `STU2600147`
  - `Instructor`: `INS2600183`
  - `Admin`: `ADM2600129`
- The Domain does not access the database; the handler retrieves `sequence` and passes it to `UserNumberGenerator.Generate(role, sequence)`.

---

## 2. `Uni.Application` Layer (Stubs Only — No Implementation)

### Interface & DTOs
- `Common/Interfaces/IApplicationDbContext.cs` — when starting implementation, install `MediatR` and `EF Core`, and expose `DbSet` properties for the 5 entities plus `SaveChangesAsync(CancellationToken)`.
- `Uni.Application` references `Uni.Domain` (zero NuGet packages added yet).
- DTOs and single-entity mapping extensions live under `Features/<Feature>/DTOs/` (`Auth`, `Departments`, `Courses`, `Sections`, `Users`). Multi-table query DTOs are intended to be projected directly with LINQ `.Select(...)` inside query handlers.

### Commands (11)
| Feature | Command | Implementation Notes |
|---|---|---|
| Auth | `RegisterUserCommand` | Get next `sequence` by `Role`, generate `UserNumber`, call `User.Create(...)` |
| Auth | `LoginCommand` | Validate `UserNumber` and password; return `LoginResponseDto` (no access/refresh tokens needed) |
| Auth | `LogoutCommand` | Handle sign-out (deferred to API/client layer) |
| Auth | `UpdatePasswordCommand` | Call `user.UpdatePassword(newPassword)` |
| Departments | `CreateDepartmentCommand` | Check name uniqueness, then call `Department.Create(name)` |
| Courses | `CreateCourseCommand` | Verify department exists and name is unique, then call `Course.Create(...)` |
| Sections | `CreateSectionCommand` | Fetch `maxSectionNum` for the course: `null` or `0` -> `1`, otherwise `maxSectionNum + 1`, then call `Section.Create(...)` |
| Sections | `DeleteSectionCommand` | Ensure no enrolled students exist (`SectionErrors.HasEnrolledStudents`) before deletion |
| Enrollments | `EnrollInSectionCommand` | Verify `Student` role, capacity via `section.IsFull(activeCount)`, no duplicate enrollment, no time conflict via `HasTimeConflictWith`, then call `Enrollment.Create(...)` |
| Enrollments | `UpdateEnrollmentStateCommand` | Verify section belongs to the instructor, then call `enrollment.ChangeState(newState)` |
| Enrollments | `AssignEnrollmentGradeCommand` | Verify section belongs to the instructor, then call `enrollment.AssignGrade(grade)` |

### Queries (10)
| Feature | Query | Screen |
|---|---|---|
| Departments | `GetDepartmentsQuery` | Departments dropdown (`Register`, `CreateCourse`, `Users` filter) |
| Courses | `GetCoursesWithSectionsQuery` | Student `Enroll` + Admin `Sections&Courses` |
| Sections | `GetSectionStudentsQuery` | Instructor — section students |
| Users | `GetUsersQuery` | Admin `Users` (filter by `Department`, `Role`, `Search`) |
| Users | `GetInstructorsLookupQuery` | Admin `CreateSection` — instructors dropdown |
| Users | `GetStudentProfileQuery` | Student `Profile` |
| Users | `GetStudentGradesSummaryQuery` | Student `Calc` |
| Users | `GetStudentScheduleQuery` | Student `Sche` |
| Users | `GetInstructorProfileQuery` | Instructor `Profile` |
| Users | `GetAdminProfileQuery` | Admin `Profile` |

---

## 3. Notes for EF Core Configurations

1. **`Enrollment` primary key:** Composite PK on `(StudentId, SectionId)` (does not inherit `BaseEntity`).
2. **Unique indexes:**
   - `User.UserNumber` (labeled `UNumber` in the schema diagram — agree on the DB column name).
   - `(Section.CourseId, Section.SectionNum)` to prevent duplicate section numbers within the same course.
3. **Recommended length:** `User.UserNumber` with `MaxLength(20)` to leave headroom above the current 10-character format.
4. **Columns not shown on the schema diagram:** `User.Password` (stored as plain text for demo scope — no hashing/JWT/refresh tokens) and `BaseEntity.CreatedAt` on the 4 inherited entities.
5. **Foreign keys:** Domain entities have no navigation properties; configure relationships by ID only (`DepartmentId`, `CourseId`, `InstructorId`, `StudentId`, `SectionId`).
6. **`BaseEntity.Id`:** Generated in code via `Guid.NewGuid()`, so configure EF Core value generation accordingly.
7. **Capacity count (`Capacity = 10`):** When counting enrolled students for a section, exclude dropped enrollments (decide whether to count `State == EnrollmentState.Enrolled` or `State != EnrollmentState.Dropped`).

---

## 4. Notes for API Auth (Simple Cookie Authentication)

No ASP.NET Core Identity, no JWT, and no access/refresh tokens are needed for this demo project. Use built-in ASP.NET Core Cookie Authentication:

1. **Setup (`Program.cs`):**
   - Register `AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie()` and `AddAuthorization()`.
   - Call `UseAuthentication()` and `UseAuthorization()` before mapping endpoints.
   - In ASP.NET Core (.NET 10), API endpoints automatically return `401`/`403` instead of `302` redirects (or apply `.DisableCookieRedirect()` on the `/api` route group).
2. **`Login`:** Validate credentials via `LoginCommand`, then create a `ClaimsPrincipal` (`NameIdentifier`, `Name`, `Role`) and call `httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal)`.
3. **`Logout`:** Call `httpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme)`.
4. **Current user on refresh:** Expose a lightweight `GET /api/auth/me` endpoint that reads the current user's claims from `httpContext.User`.
5. **Protected endpoints:** Apply `.RequireAuthorization()` and read `UserId` / `Role` from `httpContext.User` instead of trusting client-sent IDs.
6. **Cross-origin frontend (if different port):** Configure CORS to allow credentials, and send requests with credentials enabled (`credentials: "include"` in `fetch` or `withCredentials: true` in `axios`).

