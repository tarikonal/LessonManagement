# LessonManagement CRM

ASP.NET Core API for course providers — enrollments, parents, installments, and receivables in one place.

Designed for an English language school, but usable by any institution that sells courses: language schools, exam prep centers, music schools, tutoring chains, and similar businesses.

---

## What it does

| Area | Capabilities |
|------|----------------|
| **Organization** | Branches, classrooms, academic periods, course/lesson catalog, level-based pricing |
| **People** | Students, parents (veli), student–parent relationships |
| **Sales** | Enrollments (contracts), payment plans, installments |
| **Collections** | Payments, aging / receivables reporting, payment reminders |
| **Portals** | Parent portal endpoints, CRM dashboard |
| **Security** | JWT authentication & role-based access |

Typical flow: create branch & period → register student + parent → enroll in a course → generate a payment plan → collect installments → track overdue balances.

---

## Stack

- **.NET 10** / ASP.NET Core Web API  
- **EF Core 8** + **SQL Server**  
- **ASP.NET Identity** + **JWT**  
- Automatic schema migrate on startup (`Database.Migrate()`)  
- Optional GitHub Actions → FTP deploy (GüzelHosting / Plesk-style Windows hosting)

```
API/             Controllers, JWT, Swagger
Domain/          Entities, DTOs, enums
Infrastructure/  EF Core, migrations, services
```

---

## API surface (high level)

| Controller | Purpose |
|------------|---------|
| `/api/account` | Register / login, JWT |
| `/api/branches` | Branches |
| `/api/classrooms` | Classrooms |
| `/api/academicperiods` | Academic periods |
| `/api/lesson` | Courses / lessons |
| `/api/levelprices` | Prices by language level |
| `/api/student` | Students |
| `/api/parents` | Parents |
| `/api/enrollments` | Contracts / enrollments |
| `/api/paymentplans` | Payment plans |
| `/api/installments` | Installments |
| `/api/payments` | Payment records |
| `/api/reminders` | Payment reminders |
| `/api/crmreports` | Aging & collection reports |
| `/api/crmdashboard` | Dashboard aggregates |
| `/api/parentportal` | Parent-facing views |

Swagger is available when the API is running (`/swagger`).

---

## Getting started

### Prerequisites

- .NET 10 SDK  
- SQL Server or LocalDB  

### Local run

1. Clone the repo.
2. Set `ConnectionStrings:DefaultConnection` in `API/appsettings.json` (LocalDB example is already there).
3. Restore & run:

```bash
dotnet restore
dotnet run --project API
```

On first start, EF applies migrations and creates the database schema.

Create at least one admin (and optionally a user) via `/api/account` before calling protected endpoints.

### Production notes

- Put live connection string and JWT secret in **GitHub Actions secrets** (not in the repo). Deploy workflow writes `appsettings.json` at publish time.
- Target hosting needs the **ASP.NET Core 10** runtime / Hosting Bundle.
- Prefer an **empty** SQL Server database for the first CRM deploy so `InitialCreate` can run cleanly.

---

## TODO

- [ ] **Real virtual POS / credit-card integration** — payment recording and installment status exist; live bank/POS (3-D Secure, callback, reconciliation) is not wired yet. Current POS path is mock/placeholder for development.
- [ ] Production-ready email/SMS provider configuration for reminders (channel model exists; provider hardening TBD).
- [ ] Frontend / admin UI (this repository is the API backend).

---

## License / use

Built as an operational CRM for course businesses. Fork and adapt to your institution’s pricing, branches, and collection rules.
