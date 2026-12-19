# TicketHub API

A RESTful IT helpdesk ticket management API built with ASP.NET Core 10 following Clean Architecture principles.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | ASP.NET Core 10 Web API |
| ORM | Entity Framework Core 10 |
| Database | SQL Server (production) / SQLite (development) |
| Auth | ASP.NET Identity + JWT Bearer |
| Validation | FluentValidation |
| API Docs | OpenAPI (Swagger) |

## Architecture

```
TicketHub/
├── TicketHub.API/              # API layer — controllers, middleware, program entry
├── TicketHub.Application/      # Business logic — services, DTOs, interfaces, validators
├── TicketHub.Domain/           # Entities, enums (no dependencies)
└── TicketHub.Infrastructure/   # EF Core, repositories, identity services
```

## Domain Model

| Entity | Description |
|--------|-------------|
| Department | Organizational unit that owns tickets |
| Ticket | A support request submitted by an employee |
| TicketComment | A message on a ticket (public or internal) |
| TicketAssignmentHistory | Audit log of agent assignment changes |
| TicketStatusHistory | Audit log of ticket status transitions |

### Ticket Status Flow

```
Open → InProgress → Resolved → Closed
```

Transitions are enforced — you cannot skip steps or reopen a closed ticket.

### Ticket Priority Values (Enum)

| Value | Label |
|-------|-------|
| 1 | Low |
| 2 | Medium |
| 3 | High |
| 4 | Critical |

## Roles

| Role | Capabilities |
|------|-------------|
| Admin | Full access — manage departments, users, all tickets |
| Agent | View and act on assigned tickets; update status; add internal/public comments |
| Employee | Create tickets in their department; view and comment on own tickets |

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server (or use SQLite for local dev — see below)

### Production (SQL Server)

Set `DefaultConnection` to a SQL Server connection string in `appsettings.json`. Migrations will run automatically on startup.

## Authentication

All endpoints except `POST /api/Auth/register` and `POST /api/Auth/login` require a JWT Bearer token.

**Register:**
```http
POST /api/Auth/register
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Pass@1234",
  "fullName": "John Doe"
}
```

**Login:**
```http
POST /api/Auth/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "Pass@1234"
}
```

Response includes a `token` field. Pass it on subsequent requests:

```
Authorization: Bearer <token>
```

Newly registered users receive the **Employee** role. An Admin can promote them via `PUT /api/User/{id}/role`.

## API Endpoints

### Auth

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | /api/Auth/register | None | Register a new user (Employee role) |
| POST | /api/Auth/login | None | Login and receive JWT |

### Departments

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/Department | Required | List all departments |
| GET | /api/Department/{id} | Required | Get department by ID |
| POST | /api/Department | Admin | Create department |
| PUT | /api/Department/{id} | Admin | Update department |
| DELETE | /api/Department/{id} | Admin | Delete department (fails if department has tickets) |

### Users

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/User | Admin | List all users |
| GET | /api/User/{id} | Admin | Get user by ID |
| PUT | /api/User/{id}/department | Admin | Assign user to a department |
| PUT | /api/User/{id}/role | Admin | Change user role (Admin / Agent / Employee) |

### Tickets

| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| GET | /api/Ticket | Required | List tickets (scoped by role — see below) |
| POST | /api/Ticket | Employee | Create a ticket in your department |
| GET | /api/Ticket/{id} | Required | Get ticket by ID (own ticket only for Employee) |
| PUT | /api/Ticket/{id}/assign | Admin | Assign ticket to an Agent in the same department |
| PUT | /api/Ticket/{id}/status | Admin, Agent | Advance ticket status |
| GET | /api/Ticket/{id}/comments | Required | Get comments (internal comments hidden from Employee) |
| POST | /api/Ticket/{id}/comments | Required | Add comment (only Admin/Agent can add internal) |
| GET | /api/Ticket/{id}/assignment-history | Admin | Full assignment audit trail |
| GET | /api/Ticket/{id}/status-history | Admin | Full status change audit trail |
| GET | /api/Ticket/dashboard | Required | Stats scoped by role |

### Ticket List Scoping by Role

| Role | Sees |
|------|------|
| Admin | All tickets |
| Agent | Tickets assigned to them |
| Employee | Tickets they created |

### Ticket Filtering (GET /api/Ticket)

| Query Param | Type | Example | Notes |
|-------------|------|---------|-------|
| pageNumber | int | `?pageNumber=1` | Default: 1 |
| pageSize | int | `?pageSize=10` | Default: 10 |
| status | string or int | `?status=Open` or `?status=1` | Valid: Open(1), InProgress(2), Resolved(3), Closed(4) |
| priority | int | `?priority=3` | 1=Low, 2=Medium, 3=High, 4=Critical |
| departmentId | int | `?departmentId=2` | Admin only |

### Ticket Status Values (Enum)

| Value | String | Allowed Next Status |
|-------|--------|---------------------|
| 1 | Open | InProgress |
| 2 | InProgress | Resolved |
| 3 | Resolved | Closed |
| 4 | Closed | — (terminal) |

### Comments

Comments have an `isInternal` flag:

- `isInternal: false` — visible to all users with ticket access
- `isInternal: true` — visible to Admin and Agent only; Employees cannot create or see internal comments

## Password Requirements

- Minimum 8 characters
- At least one uppercase letter
- At least one lowercase letter
- At least one digit
