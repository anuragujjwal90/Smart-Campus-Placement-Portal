# Smart Campus Placement Portal (ASP.NET Core Web API)

Hackathon-ready starter backend for the Smart Campus Placement Portal problem statement. Uses ASP.NET Core 10, C#, EF Core, SQL Server, ASP.NET Core Identity, JWT and Swagger.

## Requirements
- .NET 10 SDK
- SQL Server or SQL Server LocalDB
- Visual Studio 2022 (latest) or VS Code

## Setup
1. Open this folder in Visual Studio or VS Code.
2. In `appsettings.json`, update `ConnectionStrings:DefaultConnection` if your SQL Server instance is not LocalDB.
3. Replace `Jwt:Key` with a long random secret (32+ characters). Do not commit a real secret.
4. Open terminal in this project folder and run:

```bash
dotnet restore
dotnet tool install --global dotnet-ef
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```

5. Open the Swagger URL printed in terminal, usually `https://localhost:xxxx/swagger`.

## API quick flow
- `POST /api/auth/register` — register a Student (registration creates Student role/profile).
- `POST /api/auth/login` — get JWT token. Click **Authorize** in Swagger and enter `Bearer <token>`.
- Create recruiter/officer users separately (e.g. assign role through a development-only admin process); never expose role assignment to public registration.
- `GET /api/jobs` — list active job drives.
- `POST /api/jobs` — Recruiter or PlacementOfficer creates a job.
- `POST /api/applications?jobDriveId=1` — Student applies.
- `GET /api/applications/my` — Student sees own applications.
- `GET /api/applications/job/1` — Recruiter/PlacementOfficer views applicants.
- `PUT /api/applications/1/status` — update status to Applied, Shortlisted, Rejected or Selected.
- `GET /api/dashboard` — PlacementOfficer dashboard statistics.
- `POST /api/students/me/resume` — Student uploads PDF/DOC/DOCX resume (max 5 MB).

## Roles
Roles are created automatically at startup: `Student`, `Recruiter`, `PlacementOfficer`. Public registration intentionally assigns only Student. For hackathon testing, assign Recruiter/PlacementOfficer role to test users using a trusted admin script or database seed; don't allow users to choose privileged roles during public signup.

## Notes
- The project has global exception handling and model validation via `[ApiController]`.
- Applications have a unique StudentProfileId + JobDriveId index to prevent duplicate applications.
- Resume files are saved to `wwwroot/resumes` using generated filenames.
- For production, add file scanning, secure resume download authorization, rate limiting, stricter CORS, HTTPS-only deployment, secrets management and audit logging.
- Swagger UI is enabled in Development.
