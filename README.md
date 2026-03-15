# BlaInterview — Task Manager

Full-stack task management application built for the Ballast Lane technical interview.

**Stack:** .NET 8 · ASP.NET Web API · ADO.NET · SQL Server · React · Vite · TypeScript

---

## Architecture

Clean Architecture with four layers:

```
Domain       → Entities, repository interfaces (no dependencies)
Application  → Services, DTOs, business logic (depends on Domain)
Infrastructure → ADO.NET repositories, BCrypt, JWT (depends on Domain + Application)
Api          → ASP.NET controllers, JWT middleware, DI wiring
```

Frontend is a separate Vite + React app consuming the API.

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Node.js 20+](https://nodejs.org)
- SQL Server (local or Docker)

---

## Quick Start

### 1 — Database

Run the scripts in order against your SQL Server instance:

```sql
-- 1. Create schema
sqlcmd -S localhost -E -i database/schema.sql

-- 2. Insert seed data
sqlcmd -S localhost -E -i database/seed.sql
```

Or open them in SSMS and execute manually.

### 2 — API

Update the connection string in `src/BlaInterview.Api/appsettings.json` if needed:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=BlaInterview;Trusted_Connection=True;TrustServerCertificate=True;"
}
```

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

| Email | Password |
|-------|----------|
| demo@example.com | demo1234 |
| alice@example.com | alice123 |

---

## API Endpoints

### Auth (`/api/auth`)

| Method | Route | Auth | Description |
|--------|-------|------|-------------|
| GET | `/health` | None | Health check |
| POST | `/register` | None | Register new user |
| POST | `/login` | None | Login, returns JWT |
| GET | `/me` | JWT | Current user profile |

### Tasks (`/api/tasks`) — all require JWT

| Method | Route | Description |
|--------|-------|-------------|
| GET | `/` | Get all user's tasks |
| GET | `/{id}` | Get task by ID |
| POST | `/` | Create task |
| PUT | `/{id}` | Update task |
| DELETE | `/{id}` | Delete task |

**Task statuses:** `Pending` · `InProgress` · `Completed` · `Cancelled`

---

## Running Tests

```bash
dotnet test
```

38 tests across 4 projects — Domain, Application, Infrastructure, Api.

---

## User Story

> **As a developer**, I want to manage my work tasks in one place so I can track what I'm working on, what's done, and what's coming up — without relying on spreadsheets or sticky notes.

**Acceptance criteria:**
- I can register and log in securely
- I can create tasks with a title, description, status, and due date
- I can view, edit, and delete my own tasks
- Other users cannot see or modify my tasks
