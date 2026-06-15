# AdvSWEProject

ASP.NET Core 8 Web API for managing a gym/fitness center. The API includes members, trainers, membership plans, workout classes, enrollments, payments, a dashboard summary, and JWT-based admin authentication with refresh tokens.

## Features

- Admin login with JWT access token
- Refresh token generation, rotation, and revocation
- Role-based authorization for protected admin operations
- CRUD endpoints for members, trainers, membership plans, and workout classes
- Enrollment and payment management
- Dashboard summary endpoint
- Entity Framework Core with SQL Server
- Seed data for admin, members, trainers, plans, classes, enrollments, and payments
- Request validation using data annotations
- Swagger UI with Bearer token support

## Tech Stack

- .NET 8
- ASP.NET Core Web API
- Entity Framework Core 8
- SQL Server
- JWT Bearer Authentication
- BCrypt.Net-Next
- Swagger / Swashbuckle

## Getting Started

### Prerequisites

- .NET 8 SDK
- SQL Server or SQL Server Express
- Visual Studio 2022, Rider, or VS Code

### Clone and Open

Open the solution:

```powershell
AdvSWE_Project.sln
```

Or from the terminal:

```powershell
cd "D:\asp net core\AdvSWE_Project-master\AdvSWE_Project-master\AdvSWE_Project-master"
```

### Configure Database

The active connection string is in:

```text
AdvSWEProject/appsettings.json
```

Default local SQL Server connection:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=.;Database=AdvancedSweProject;Trusted_Connection=True;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

If you use another SQL Server instance, update `Server=.` accordingly.

### Apply Migrations

Run:

```powershell
dotnet ef database update --project AdvSWEProject
```

This creates the database schema and inserts seed data.

### Run the API

```powershell
dotnet run --project AdvSWEProject
```

Swagger UI is available at the application root when running locally.

## Seeded Admin

Use this account to login:

```text
Username: admin
Password: admin123
```

## Authentication

### Login

```http
POST /api/Auth/login
Content-Type: application/json
```

```json
{
  "username": "admin",
  "password": "admin123"
}
```

Successful response includes:

```json
{
  "token": "jwt-access-token",
  "refreshToken": "refresh-token",
  "username": "admin",
  "expiresAt": "2026-06-15T12:00:00Z",
  "refreshTokenExpiresAt": "2026-06-22T12:00:00Z"
}
```

Use the access token in protected requests:

```http
Authorization: Bearer your-jwt-access-token
```

### Refresh Token

```http
POST /api/Auth/refresh-token
Content-Type: application/json
```

```json
{
  "refreshToken": "your-refresh-token"
}
```

### Revoke Refresh Token

Requires an admin JWT.

```http
POST /api/Auth/revoke-refresh-token
Authorization: Bearer your-jwt-access-token
Content-Type: application/json
```

```json
{
  "refreshToken": "your-refresh-token"
}
```

## Authorization Rules

- Login and refresh-token endpoints are public.
- Read endpoints require authentication.
- Create, update, and delete endpoints require the `Admin` role.

## Main Endpoints

### Auth

| Method | Endpoint | Description |
| --- | --- | --- |
| POST | `/api/Auth/login` | Login admin and generate tokens |
| POST | `/api/Auth/refresh-token` | Generate a new access/refresh token pair |
| POST | `/api/Auth/revoke-refresh-token` | Revoke a refresh token |

### Members

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/Members` | Get all members |
| GET | `/api/Members/{id}` | Get member by id |
| POST | `/api/Members` | Add member |
| PUT | `/api/Members/{id}` | Update member |
| DELETE | `/api/Members/{id}` | Delete member |

### Trainers

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/Trainers` | Get all trainers |
| GET | `/api/Trainers/{id}` | Get trainer by id |
| POST | `/api/Trainers` | Add trainer |
| PUT | `/api/Trainers/{id}` | Update trainer |
| DELETE | `/api/Trainers/{id}` | Delete trainer |

### Membership Plans

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/MembershipPlans` | Get all membership plans |
| GET | `/api/MembershipPlans/{id}` | Get membership plan by id |
| POST | `/api/MembershipPlans` | Add membership plan |
| PUT | `/api/MembershipPlans/{id}` | Update membership plan |
| DELETE | `/api/MembershipPlans/{id}` | Delete membership plan |

### Workout Classes

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/WorkoutClasses` | Get all workout classes |
| GET | `/api/WorkoutClasses/{id}` | Get workout class by id |
| GET | `/api/WorkoutClasses/trainer/{trainerId}` | Get classes for a trainer |
| POST | `/api/WorkoutClasses` | Add workout class |
| PUT | `/api/WorkoutClasses/{id}` | Update workout class |
| DELETE | `/api/WorkoutClasses/{id}` | Delete workout class |

### Enrollments

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/Enrollments/member/{memberId}` | Get enrollments for a member |
| GET | `/api/Enrollments/class/{classId}` | Get enrollments for a class |
| POST | `/api/Enrollments` | Enroll a member in a class |
| DELETE | `/api/Enrollments/{id}` | Delete enrollment |

Example enrollment body:

```json
{
  "memberId": "11111111-1111-1111-1111-111111111111",
  "classId": "5ef6c286-501a-4b87-982d-70a0cbd85e18"
}
```

### Payments

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/Payments` | Get all payments |
| GET | `/api/Payments/member/{memberId}` | Get payments for a member |
| POST | `/api/Payments` | Add payment |
| DELETE | `/api/Payments/{paymentId}` | Delete payment |

### Dashboard

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/Dashboard` | Get dashboard summary |

## Validation

The API validates request DTOs using data annotations such as:

- `[Required]`
- `[StringLength]`
- `[EmailAddress]`
- `[Phone]`
- `[Range]`

Invalid requests return automatic `400 Bad Request` responses because controllers use `[ApiController]`.

## Common Issues

### SQL Server SSL Certificate Error

If you see:

```text
The certificate chain was issued by an authority that is not trusted.
```

Make sure the connection string includes:

```text
Encrypt=True;TrustServerCertificate=True
```

### Database Not Updated

If refresh token columns are missing, run:

```powershell
dotnet ef database update --project AdvSWEProject
```

## Build

```powershell
dotnet build AdvSWE_Project.sln
```

Expected result:

```text
Build succeeded.
0 Warning(s)
0 Error(s)
```
