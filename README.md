# StudentRosterDbApi — Week 6 Laboratory

A complete ASP.NET Core Web API project based on the uploaded **CC-APPSDEV22 Week 6** laboratory. It implements:

- One-to-many Student → Department relationship.
- Many-to-many Student ↔ Course relationship.
- DTOs and AutoMapper to control API payloads.
- Service layer with database transactions and audit logging for create/delete.
- Data Annotation validation.
- JWT authentication and Admin-only deletion.
- Swagger/OpenAPI documentation and a global JSON 500 handler.

## Requirements

- .NET 8 SDK
- Visual Studio Code (C# Dev Kit recommended)
- Internet access on first run so NuGet can restore packages

## Run in VS Code

Open this folder in VS Code, then open Terminal:

```bash
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.22
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet watch run
```

Open the Swagger URL printed in the terminal (usually `https://localhost:xxxx/swagger`).

> The app also calls `Database.Migrate()` on startup. Create the initial migration once with the command above before first run.

## Test the API

### 1. Login and get a JWT

`POST /api/auth/login`

```json
{
  "username": "admin",
  "password": "password123"
}
```

Copy the `token` value from the response. In Swagger, click **Authorize** and paste the token (without adding another `Bearer ` prefix; Swagger's bearer scheme handles it).

These are intentionally mock laboratory credentials, not production authentication.

### 2. List students

`GET /api/students`

A request without a token should return **401 Unauthorized**.

### 3. Create a student

`POST /api/students`

The startup seed creates Department ID `1` and Course IDs `1` and `2` in a fresh database.

```json
{
  "firstName": "Jamie",
  "lastName": "Santos",
  "yearLevel": 2,
  "departmentId": 1,
  "courseIds": [1, 2]
}
```

Try `yearLevel: 7` or an empty first name to see **400 Bad Request** validation.

### 4. Delete a student

`DELETE /api/students/{id}` requires a JWT containing the `Admin` role. The delete and audit record are committed together in one transaction.

## Database and migrations

The SQLite database file is `studentroster.db` and is ignored by Git. If you already have a Week 5 database, the nullable `DepartmentId` helps avoid the foreign-key migration issue described on pages 14–17 of the lab handout.

If you need to recreate a local lab database, stop the app, delete `studentroster.db`, then run:

```bash
dotnet ef database update
```

## Suggested Git submission workflow

```bash
git init
git add .
git commit -m "Complete Week 6 Student Roster API"
git tag attempt-2
```

Push the repository to GitHub and submit its URL as required by the handout. Add your own PDF documentation, screenshots, course/name details, and GitHub/Drive links before submission.

## Important production note

This is a classroom demo. Before production use, move the JWT signing key to user secrets/environment variables, use a real identity provider and hashed passwords, enforce HTTPS, and review authorization and error logging.
