# BlaInterview — Task Manager

Full-stack task management application built for the Ballast Lane technical interview exercise.

**Stack:** .NET 8 · ASP.NET Web API · ADO.NET · SQL Server · React · Vite · TypeScript

---

## User Story

> **As a developer on a small team**, I want to manage my work tasks in a single, centralised place — so I can create, track, update, and complete them without relying on spreadsheets, sticky notes, or memory.

**Context:** Developers frequently context-switch between multiple responsibilities. Without a lightweight tracking tool, tasks get forgotten or duplicated. This application solves that with a simple, secure, personal task list.

**Acceptance criteria:**
- I can register an account and log in securely
- I can create a task with a title, description, status, and due date
- I can view all my tasks in a list
- I can update a task's details or status at any time
- I can delete tasks I no longer need
- I can only see and modify my own tasks — other users' data is never exposed

---

## Architecture

The project follows **Clean Architecture**, organising code into four concentric layers where **dependencies only point inward**. The Domain layer has zero external dependencies; outer layers depend on inner layers, never the reverse.

```
┌──────────────────────────────────────────────────┐
│  API (ASP.NET Web API)                           │
│  Controllers, JWT middleware, DI wiring          │
│  ┌────────────────────────────────────────────┐  │
│  │  Infrastructure                            │  │
│  │  ADO.NET repositories, BCrypt, JWT impl   │  │
│  │  ┌──────────────────────────────────────┐ │  │
│  │  │  Application                         │ │  │
│  │  │  Services, DTOs, business logic      │ │  │
│  │  │  ┌──────────────────────────────┐   │ │  │
│  │  │  │  Domain                      │   │ │  │
│  │  │  │  Entities, interfaces, enums │   │ │  │
│  │  │  └──────────────────────────────┘   │ │  │
│  │  └──────────────────────────────────────┘ │  │
│  └────────────────────────────────────────────┘  │
└──────────────────────────────────────────────────┘
```

| Layer | Project | Responsibility |
|---|---|---|
| **Domain** | `BlaInterview.Domain` | Entities (`TaskItem`, `User`), repository interfaces, enums. No external dependencies. |
| **Application** | `BlaInterview.Application` | `TaskService`, `UserService`, DTOs. Contains all business rules. Depends only on Domain interfaces. |
| **Infrastructure** | `BlaInterview.Infrastructure` | ADO.NET repository implementations, BCrypt password hashing, JWT token generation, SQL connection factory. |
| **API** | `BlaInterview.Api` | ASP.NET controllers, JWT middleware, dependency injection wiring. Entry point only — no business logic. |

The **React frontend** is a separate application that consumes the API over HTTP.

---

## Design Choices

### Why Clean Architecture?

The primary benefit is **independence of business rules from infrastructure decisions**. `TaskService` knows nothing about SQL Server — it depends only on `ITaskRepository`. If the database were replaced with MongoDB tomorrow, only `TaskRepository` changes; the business logic and tests are untouched.

This also makes the codebase naturally testable: Application layer tests mock `ITaskRepository` with Moq and run with no database at all.

### Why ADO.NET instead of Entity Framework or Dapper?

Required by the exercise, and defensible in practice: ADO.NET gives **full, explicit control over SQL**. There is no query generation magic, no ORM overhead, and no hidden N+1 problems. Every SQL statement in `TaskRepository` and `UserRepository` is exactly what runs against the database — transparent, debuggable, and fast.

### Why SQL Server?

Relational data maps naturally to this domain: tasks belong to users via a foreign key, queries are predictable, and SQL Server's ACID compliance ensures data integrity. Windows Authentication removes the need to manage a separate DB password locally.

### Why JWT for authentication?

JSON Web Tokens are **stateless** — the server stores no session data. The token contains the user's identity as signed claims and expires automatically. This fits a REST API perfectly: any API instance can validate the token without shared session storage.

### Why BCrypt for password hashing?

BCrypt is intentionally slow (configurable work factor), making it resistant to brute-force and rainbow table attacks. Passwords are never stored in plain text — only the hash is persisted. Verification happens by hashing the candidate password and comparing hashes.

### Why React + Vite + TypeScript?

React's component model keeps UI concerns well-separated. Vite provides near-instant hot module replacement during development. TypeScript adds static typing that catches integration mismatches (e.g. a field rename in a DTO) at compile time rather than at runtime.

### Dependency Inversion in practice

```
TasksController
    └── ITaskService          (Application interface)
            └── TaskService   (Application implementation)
                    └── ITaskRepository   (Domain interface)
                            └── TaskRepository   (Infrastructure implementation)
```

`TaskService` is testable in complete isolation — tests inject `Mock<ITaskRepository>()` and never touch a database.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org)
- SQL Server (LocalDB, SQL Express, or full instance)

---

## Quick Start

### 1 — Database

Run the scripts in order against your SQL Server instance (SSMS or `sqlcmd`):

```bash
# With sqlcmd — adjust -S to your server name
sqlcmd -S "(localdb)\mssqllocaldb" -E -i database/schema.sql
sqlcmd -S "(localdb)\mssqllocaldb" -E -i database/seed.sql
```

Or open each file in SSMS and execute manually.

### 2 — API

Update the connection string in [`src/BlaInterview.Api/appsettings.json`](src/BlaInterview.Api/appsettings.json) to match your SQL Server instance:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=BlaInterview;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

Set a JWT secret (minimum 32 characters):

```json
"Jwt": {
  "Secret": "your-long-random-secret-here-at-least-32-chars",
  "Issuer": "BlaInterview",
  "Audience": "BlaInterviewUsers"
}
```

Start the API:

```bash
cd src/BlaInterview.Api
dotnet run
```

API runs at **http://localhost:5000** · Swagger UI at **http://localhost:5000/swagger**

### 3 — Frontend

```bash
cd frontend
npm install
npm run dev
```

Frontend runs at **http://localhost:5173**

---

## Demo Credentials

Seeded by `database/seed.sql` for demo purposes:

| Email | Password | Role |
|-------|----------|------|
| demo@example.com | demo1234 | Standard user |
| alice@example.com | alice123 | Standard user |

---

## API Endpoints

### Auth — `/api/auth`

| Method | Route | Auth required | Description |
|--------|-------|:---:|-------------|
| GET | `/health` | No | Public health check |
| POST | `/register` | No | Create a new user account |
| POST | `/login` | No | Authenticate and receive a JWT |
| GET | `/me` | Yes (JWT) | Return the current user's profile |

### Tasks — `/api/tasks`

All task endpoints require a valid JWT (`Authorization: Bearer <token>`).

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/` | List all tasks belonging to the authenticated user |
| GET | `/{id}` | Get a single task by ID |
| POST | `/` | Create a new task |
| PUT | `/{id}` | Update an existing task |
| DELETE | `/{id}` | Delete a task |

**Task status values:** `Pending` · `InProgress` · `Completed` · `Cancelled`

---

## Running Tests

```bash
dotnet test
```

Tests are distributed across all four projects:

| Project | What is tested |
|---|---|
| `BlaInterview.Domain.Tests` | Entity construction, validation rules |
| `BlaInterview.Application.Tests` | `TaskService` and `UserService` business logic with mocked repositories |
| `BlaInterview.Infrastructure.Tests` | `BcryptPasswordHasher` hashing and verification |
| `BlaInterview.Api.Tests` | Controller responses, authorization enforcement |

---

## Project Structure

```
BlaInterview/
├── src/
│   ├── BlaInterview.Domain/
│   │   ├── Entities/          TaskItem.cs, User.cs
│   │   ├── Enums/             TaskItemStatus.cs
│   │   └── Interfaces/        ITaskRepository.cs, IUserRepository.cs
│   ├── BlaInterview.Application/
│   │   ├── DTOs/              TaskDto.cs, UserDto.cs (CreateTask, UpdateTask, Login, Register)
│   │   ├── Interfaces/        ITaskService.cs, IUserService.cs, IPasswordHasher.cs, IJwtTokenGenerator.cs
│   │   └── Services/          TaskService.cs, UserService.cs
│   ├── BlaInterview.Infrastructure/
│   │   ├── Data/              SqlConnectionFactory.cs
│   │   ├── Repositories/      TaskRepository.cs, UserRepository.cs
│   │   └── Security/          BcryptPasswordHasher.cs, JwtTokenGenerator.cs
│   └── BlaInterview.Api/
│       ├── Controllers/       TasksController.cs, AuthController.cs
│       └── Program.cs
├── tests/
│   ├── BlaInterview.Domain.Tests/
│   ├── BlaInterview.Application.Tests/
│   ├── BlaInterview.Infrastructure.Tests/
│   └── BlaInterview.Api.Tests/
├── frontend/
│   └── src/
│       ├── api/               axiosClient.ts, tasksApi.ts, authApi.ts
│       ├── components/        TaskList.tsx, TaskForm.tsx, TaskCard.tsx, Navbar.tsx
│       ├── context/           AuthContext.tsx
│       ├── pages/             LoginPage.tsx, RegisterPage.tsx, TasksPage.tsx
│       └── types/             task.ts, user.ts
└── database/
    ├── schema.sql
    └── seed.sql
```

---

## GenAI Tools — Process and Reflection

### Tool used
[Claude Code](https://claude.ai/claude-code) (Anthropic's CLI coding agent), running directly inside VS Code.

### The prompt I used to initiate the project

> *"I need to build a full-stack task management application for a technical interview. The requirements are: Clean Architecture with .NET 8, ASP.NET Web API, ADO.NET (no Entity Framework, Dapper, or Mediator), SQL Server, JWT authentication with BCrypt password hashing, xUnit + Moq tests for all layers, and a React + Vite + TypeScript frontend. The app should have CRUD for tasks (title, description, status, due_date) and user registration/login. Can you scaffold the solution structure and generate the implementation layer by layer?"*

### How I validated the AI's suggestions

1. **Structure review first** — before accepting any code, I reviewed the proposed layer structure against Clean Architecture principles. I confirmed dependency directions were correct (no Domain references to Infrastructure, etc.).
2. **Package version verification** — the initial scaffold tried to add `Microsoft.AspNetCore.Authentication.JwtBearer` at its latest version, which targeted .NET 10 and was incompatible with .NET 8. I caught this from the `dotnet add package` error and pinned the version to `8.0.0`.
3. **SQL review** — I read every ADO.NET query in the repositories to confirm correct parameterisation (preventing SQL injection) and that the column names matched the schema.
4. **Auth flow tracing** — I manually traced the login flow from controller → service → repository → password verification → JWT generation to confirm the token was correctly scoped to the user.

### Corrections and improvements made

- Fixed the JWT Bearer package version mismatch (net10 → net8.0 compatible version)
- Corrected the frontend `node_modules` native binding issue caused by switching Node.js versions between install and run — identified root cause and resolved with a clean reinstall
- Verified BCrypt work factor is appropriate for the use case
- Confirmed that `[Authorize]` on `TasksController` correctly rejects requests without a valid JWT before they reach any business logic

### Critical thinking on AI-generated code

AI tools accelerate scaffolding significantly but require a developer who understands the output. In this project, the most important checks were:
- **Does the dependency flow respect Clean Architecture?** (easy for AI to violate without explicit instructions)
- **Are queries parameterised?** (SQL injection is a common AI mistake when it inlines string interpolation)
- **Does auth actually protect routes, or just appear to?** (the `[Authorize]` attribute must be combined with correct middleware registration in `Program.cs`)

The value of GenAI here was in speed — generating boilerplate, consistent naming conventions, and test scaffolding. The value of the developer was in knowing *what to look for* when reviewing the output.
