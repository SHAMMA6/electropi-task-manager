# ElectroPi Task Manager — Build Phases

A Task Manager web app (ASP.NET Core + EF Core + SQL Server + React) built for the ElectroPi
Full Stack .NET technical task. The work is split into **4 phases**. This document tracks every
phase and its tasks; completed items are checked off.

| Phase | Focus | Status |
|-------|-------|--------|
| **Phase 1** | Backend — Clean Architecture API, EF Core, all endpoints, validation, error handling, docs | ✅ **Complete** |
| **Phase 2** | Frontend — React + TypeScript SPA, projects/tasks CRUD, **Kanban board** | ✅ **Complete** |
| **Phase 3** | Testing + Dockerization — xUnit tests, Dockerfiles, `docker compose up` one-command run | ⬜ Planned |
| **Phase 4** | Deployment + README + demo — live HTTPS URL, full README, 2–3 min video | ⬜ Planned |

---

## Guiding principle

The task explicitly says *"no need to over-engineer."* The strategy is to deliver **exactly the
spec** with clean, disciplined execution, plus a few high-value differentiators that are *effort,
not extra scope*: a Kanban board (which is literally the required "change status directly"
feature, elevated), a one-command Docker run, a live URL, tests, and a strong README. Clean
Architecture + CQRS is used, but handlers are kept **thin** so the structure reads as good
judgment rather than ceremony.

---

## ✅ Phase 1 — Backend (COMPLETE)

Full ASP.NET Core backend on **.NET 9**, Clean Architecture across 5 projects, CQRS via MediatR,
EF Core Code First with a committed migration, and every required endpoint — verified running
end-to-end against SQL Server (LocalDB).

### Scaffolding & structure
- [x] Solution + 4 backend projects with correct **dependency direction**
      (Domain ← Application ← Infrastructure; Api → Application + Infrastructure)
- [x] `.gitignore` (.NET + node + secrets) and `.env.example` (SA password + connection string)
- [x] NuGet packages pinned: MediatR 12.4.1 (Apache-2.0, no license key), FluentValidation 11,
      EF Core 9 (SqlServer + Design), Serilog, Scalar

### Domain layer
- [x] `BaseEntity` (Guid PK + CreatedAt)
- [x] `Project` entity (Name, Description, CreatedAt, Tasks navigation)
- [x] `TaskItem` entity (Title, Description, Status, DueDate, ProjectId, CreatedAt, UpdatedAt)
- [x] `TaskItemStatus` enum (`ToDo` / `InProgress` / `Done`)

### Application layer (CQRS, thin handlers)
- [x] `IAppDbContext` abstraction + `IProjectChecker` **split seam** (Tasks never touches Projects internals)
- [x] `PagedResult<T>` + `PaginationQuery` (clamped page/size)
- [x] MediatR `ValidationBehavior` (FluentValidation) + `LoggingBehavior` (timing)
- [x] `NotFoundException`
- [x] **Projects**: Create / Update / Delete commands, GetAll (paged + search + sort) / GetById / GetProjectTasks queries — each with validators & thin handlers
- [x] **Tasks**: Create (validates project via `IProjectChecker`) / Update / Delete / ChangeStatus commands, GetAll (filter by status + projectId + paging + sort) / GetById queries
- [x] Manual DTO mapping (no AutoMapper), `Status` exposed as string

### Infrastructure layer
- [x] `AppDbContext` (: `IAppDbContext`) + entity configurations (Status stored **as string**, indexes, cascade delete)
- [x] `ProjectChecker` (in-process EF implementation of the split seam)
- [x] `DbSeeder` — 3 projects + 10 tasks across all statuses, mix of due dates incl. one overdue (idempotent)
- [x] `AppDbContextFactory` (design-time) so `dotnet ef` never needs to boot the app
- [x] **`InitialCreate` migration** committed + **`db/schema.sql`** exported

### API layer
- [x] Thin `ProjectsController` + `TasksController` (each action = one `sender.Send(...)`)
- [x] Global `IExceptionHandler` → **RFC 7807 ProblemDetails** (400 validation w/ field errors, 404, 500)
- [x] Serilog (console + rolling file) + request logging
- [x] OpenAPI + **Scalar** UI at `/scalar`
- [x] CORS policy for the SPA, `/health` check (verifies DB), JSON string-enum converter
- [x] Migrate + Seed on startup

### Endpoints delivered
| Method | Route | Purpose |
|--------|-------|---------|
| GET | `/api/projects?search=&page=&pageSize=&sort=` | List projects (paged) |
| GET | `/api/projects/{id}` | Project by id |
| POST | `/api/projects` | Create project |
| PUT | `/api/projects/{id}` | Update project |
| DELETE | `/api/projects/{id}` | Delete project (cascades tasks) |
| GET | `/api/projects/{id}/tasks` | **All tasks for a project** ✱ required |
| GET | `/api/tasks?status=&projectId=&page=&pageSize=&sort=` | List tasks — **filter by status** ✱ required |
| GET | `/api/tasks/{id}` | Task by id |
| POST | `/api/tasks` | Create task |
| PUT | `/api/tasks/{id}` | Update task |
| PATCH | `/api/tasks/{id}/status` | **Change status directly** (drives Kanban) |
| DELETE | `/api/tasks/{id}` | Delete task |
| GET | `/health` | Health check |

### Verification (all passed against LocalDB)
- [x] Solution builds clean — 0 warnings, 0 errors
- [x] App migrates + seeds on startup ("Seeded 3 projects and 10 tasks")
- [x] `GET /health` → `Healthy`; `/scalar` and `/openapi/v1.json` → 200
- [x] List / by-project / filter-by-status all return correct data
- [x] Create project + create task (enum sent as `"ToDo"`) succeed
- [x] `PATCH /tasks/{id}/status` moves `ToDo → Done` and sets `UpdatedAt`
- [x] Invalid create → **400** with `errors` dictionary; missing id → **404** ProblemDetails
- [x] Task under non-existent project → **404** via the `IProjectChecker` seam

---

## ✅ Phase 2 — Frontend (React + Kanban) (COMPLETE)

React 19 + TypeScript + Vite SPA (`/web`) with a polished, shadcn-style UI on Tailwind. Talks to
the Phase 1 API through a typed axios client and TanStack Query, and verified running live against
the backend.

### Setup & infrastructure
- [x] Vite React + TypeScript scaffold in `/web` (React 19 / Vite 8 — current toolchain)
- [x] Tailwind v3 + CSS-variable theme (purple accent, light + dark); shadcn-style UI primitives
      (Button, Input, Textarea, Label, Select, Dialog, Badge, Card, Skeleton) on Radix
- [x] sonner Toaster; `@` path alias; Vite dev proxy `/api → :5080`
- [x] Axios client (`baseURL /api`) with ProblemDetails-aware error extraction
- [x] Typed API modules (`projects.ts`, `tasks.ts`) + TanStack Query hooks + React Router

### Pages & CRUD
- [x] `ProjectsPage` — responsive card grid, debounced search, New Project, per-card edit/delete, link to detail
- [x] `ProjectDetailPage` — project header (edit/delete), Add Task, Kanban of its tasks
- [x] Project & Task create/edit dialogs — React Hook Form + Zod mirroring the backend rules
- [x] All mutations wired with query invalidation + success/error toasts
- [x] Loading skeletons, empty states, and an API-down error state

### Kanban board (the differentiator)
- [x] Three columns (To Do / In Progress / Done) via **dnd-kit**, drag handle + `DragOverlay` preview
- [x] Task cards: title, description, due-date badge, **red overdue badge**, hover edit/delete
- [x] Drag to another column → **optimistic** `PATCH /status` (instant move), **rollback + toast** on error
- [x] Droppable column highlight while dragging; keyboard-accessible drag instructions

### Verification (live against the backend)
- [x] `npm run build` — TypeScript type-check + Vite production build both pass, 0 errors
- [x] Projects page renders all 3 seeded projects from the live API
- [x] Kanban board renders seeded tasks in the correct columns; overdue task shows the red badge
- [x] Create-task dialog round-trips end-to-end (form → validation → POST → DB → cache refresh)
- [x] `npm audit` clean of app-affecting advisories (residual React Router advisories are RSC-mode only)

## ⬜ Phase 3 — Testing + Dockerization

- [ ] xUnit integration tests (WebApplicationFactory + SQLite): create project (201), project tasks,
      filter by status, PATCH status, invalid create (400), missing project (404)
- [ ] Unit tests: `CreateTaskValidator`, `ChangeTaskStatusHandler` — `dotnet test` green
- [ ] `api/Dockerfile` (multi-stage) + `web/Dockerfile` (node build → nginx) + `web/nginx.conf`
- [ ] `docker-compose.yml` (db + api + web), DB **not** port-exposed, named volume
- [ ] Verify **`docker compose up -d --build`** runs the whole app locally

## ⬜ Phase 4 — Deployment + README + Demo

- [ ] Deploy to VPS: subdomain DNS, host nginx reverse proxy, Certbot SSL — live HTTPS URL
- [ ] README: live URL + `/scalar`, one-command run, mermaid architecture diagram,
      design decisions, **Path to Microservices** section, endpoint table, testing notes
- [ ] 2–3 min demo video (lead with the Kanban drag)
- [ ] Final cleanup + tag a release

---

## Tech stack (locked)

| Area | Choice |
|------|--------|
| Backend | ASP.NET Core (.NET 9), Clean Architecture (5 projects), CQRS via MediatR |
| ORM / DB | EF Core 9 Code First + explicit migrations, SQL Server 2022 (LocalDB for local dev) |
| Validation | FluentValidation via MediatR `ValidationBehavior` |
| Errors | Global `IExceptionHandler` → RFC 7807 ProblemDetails |
| Logging / Docs | Serilog (console + file) · OpenAPI + Scalar |
| Keys / Enum | `Guid` PKs · Status stored as string |
| Frontend | React 18 + TypeScript + Vite, TanStack Query, Tailwind + shadcn/ui, RHF + Zod, dnd-kit |
| Deploy | Docker Compose (nginx + api + db) behind host nginx + Certbot |

---

## Run the backend (Phase 1)

Requires the .NET 9 SDK and any SQL Server (LocalDB works out of the box on Windows).

```bash
# From the repo root — LocalDB connection (Windows):
$env:ConnectionStrings__Default = "Server=(localdb)\MSSQLLocalDB;Database=ElectroPiTaskManager;Trusted_Connection=True;TrustServerCertificate=True"
dotnet run --project src/ElectroPi.TaskManager.Api
```

Then open **http://localhost:5080/scalar** for interactive API docs (the app migrates and seeds on
first run). Health check at `/health`.

## Run the frontend (Phase 2)

With the backend running on `:5080`, in a second terminal:

```bash
cd web
npm install
npm run dev
```

Open **http://localhost:5173**. The Vite dev server proxies `/api` to the backend, so the SPA and
API share an origin with no CORS friction (the same relative `/api` path works behind nginx in prod).
