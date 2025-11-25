# IncidentTracker API

A production‑minded, fully containerized **.NET 8 REST API** designed for real‑world backend engineering demonstration.  
This project intentionally avoids “toy app” patterns and instead showcases **clean architecture**, **modular layering**, **database‑backed domain logic**, **JWT authentication**, **testing strategy**, and **deployment readiness**.


---

# 📌 Table of Contents
- [Overview](#overview)
- [Architecture](#architecture)
- [Domain Model](#domain-model)
- [API Features](#api-features)
- [Authentication](#authentication)
- [Endpoints](#endpoints)
- [Pagination](#pagination)
- [Project Structure](#project-structure)
- [Local Development](#local-development)
- [Docker Deployment](#docker-deployment)
- [Environment Variables](#environment-variables)
- [Database Schema](#database-schema)
- [Testing](#testing)
- [Live Demo](#live-demo)
- [Future Improvements](#future-improvements)
  
---

# 🔍 Overview

**IncidentTracker** is a modular incident‑tracking system consisting of:

- **IncidentTracker.Api** – ASP.NET Core Web API
- **IncidentTracker.Core** – domain & contracts
- **IncidentTracker.Infrastructure** – EF Core + PostgreSQL + repository layer
- **IncidentTracker.Tests** – automated unit tests

The API supports:

- CRUD operations for incident tracking  
- JWT authentication  
- Pagination  
- Entity validation  
- PostgreSQL persistence  
- Swagger UI for exploration  

It is designed as a **professional backend portfolio project**.

---

# 🏛 Architecture

The project uses a **clean, layered architecture**:

```
Api (Presentation)
    ↓
Core (Domain Contracts)
    ↓
Infrastructure (Data Persistence)
```

### **Api**
Contains:
- Controllers
- DTOs
- Request validation
- Authentication layer
- Dependency injection configuration

### **Core**
Contains:
- Entities
- Enums
- Interfaces
- Domain logic (when applicable)

### **Infrastructure**
Contains:
- EF Core DbContext
- PostgreSQL migrations (if enabled)
- Repository implementation
- Configurations & mappings

This separation keeps business logic independent from the web framework and storage layer.

---

# 📦 Domain Model

## `Incident`
The central entity representing an incident in the system.

| Field        | Type                | Description |
|--------------|---------------------|-------------|
| `Id`| int | Identity PK |
| `Title` | string(200) | Short title |
| `Description` | string(4000) | Full description |
| `Severity` | enum | Low, Medium, High, Critical |
| `Status` | enum | Open, InProgress, Resolved |
| `CreatedAt` | datetime | UTC timestamp |
| `UpdatedAt` | datetime? | Last update |

---

# 🚀 API Features

- RESTful design
- JWT authentication with configurable expiry
- Repository pattern for data access
- DTO modeling to protect internal structures
- Pagination for large datasets
- Automatic database creation on startup
- Fully containerized production workflow

---

# 🔐 Authentication

Authentication uses **JWT Bearer Token**.

### Login
```
POST /api/auth/login
```

Example body:
```json
{
  "username": "admin",
  "password": "changeme"
}
```

Response:
```json
{
  "accessToken": "xxxx.yyyy.zzzz",
  "expiresAt": "2025-01-01T12:00:00Z"
}
```

Use the token:

```
Authorization: Bearer <token>
```

Protected endpoints:  
- POST /api/incidents  
- PUT /api/incidents/{id}  
- DELETE /api/incidents/{id}

---

# 📡 Endpoints

## GET `/api/incidents`
Returns paginated list of incidents.

## GET `/api/incidents/{id}`
Returns one incident.

## POST `/api/incidents` *(protected)*
Creates a new incident.

## PUT `/api/incidents/{id}` *(protected)*
Updates an incident.

## DELETE `/api/incidents/{id}` *(protected)*
Deletes an incident.

---

# 📊 Pagination

Query parameters:
```
?page=1&pageSize=10
```

Response sample:
```json
{
  "page": 1,
  "pageSize": 10,
  "totalCount": 42,
  "totalPages": 5,
  "items": [...]
}
```

---

# 🗂 Project Structure

```
IncidentTracker/
│
├── docker-compose.yml
├── Dockerfile
├── README.md
│
└── src/
    ├── IncidentTracker.Api/
    ├── IncidentTracker.Core/
    ├── IncidentTracker.Infrastructure/
    └── IncidentTracker.Tests/
```

---

# 🧑‍💻 Local Development

### Restore
```
dotnet restore
```

### Build
```
dotnet build
```

### Run
```
dotnet run --project src/IncidentTracker.Api
```

Open Swagger at:
```
http://localhost:8080/swagger
```

---

# 🐳 Docker Deployment

### Build & run:
```
docker compose up --build
```

API:
```
http://localhost:8080
```

Swagger:
```
http://localhost:8080/swagger
```

Database:
```
Host: incident-db
Port: 5432
User: incident_user
Password: incident_pass
Database: incidenttracker
```

---

# ⚙ Environment Variables

### Connection string
```
DefaultConnection=Host=incident-db;Port=5432;Database=incidenttracker;Username=incident_user;Password=incident_pass
```

### JWT settings
```
Jwt__Key=CHANGE_THIS
Jwt__Issuer=IncidentTracker
Jwt__Audience=IncidentTrackerClients
Jwt__AccessTokenMinutes=60
```

---

# 🧬 Database Schema

### Table: `incidents`

```sql
CREATE TABLE incidents (
    "Id" SERIAL PRIMARY KEY,
    "Title" VARCHAR(200) NOT NULL,
    "Description" VARCHAR(4000) NOT NULL,
    "Severity" INT NOT NULL,
    "Status" INT NOT NULL,
    "CreatedAt" TIMESTAMPTZ NOT NULL,
    "UpdatedAt" TIMESTAMPTZ NULL
);
```

EF Core automatically creates this on startup.

---

# 🧪 Tests

Run all tests:

```
dotnet test
```

Tests include:
- Repository tests
- Service-level validation tests
- Controller endpoint tests (basic)

Uses:
- xUnit
- FluentAssertions
- EF Core InMemory

---

# 🌐 Live Demo

You can access the live Swagger UI here:

👉 **https://incidenttracker.den42.tech/swagger**

### ⚠️ Disclaimer  
This API is hosted on a **personal homelab server**, not a production cloud.  
Uptime is **not guaranteed** — the server may go offline for:
- maintenance  
- updates  
- power/network failures  
- experiments  
- accidental self-inflicted chaos  

If the live endpoint is offline, you can still run the project locally or via Docker using the instructions.

---

# 🚀 Future Improvements

This repo intentionally stays minimal.  
But here are some future upgrades:

- Add user accounts & roles table
- Add refresh tokens
- Add soft deletes for incidents
- Add background processing (Hangfire/Quartz)
- Add logs with Serilog + Seq
- Add metrics (Prometheus)
- Add OpenTelemetry tracing
- Add CI pipeline (GitHub Actions)
- Add full integration tests with Testcontainers

---
