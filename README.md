|ID| Functional Requirement| Description| Status|
|--|----------------------|------------|-------|
|FR001| Project Bootstrap (API)| Initialize ASP.NET Core Minimal API (dotnet new webapi). Enable Scalar/OpenAPI.| In Progress|
|FR002| EF Core + SQLite| Add EF Core with SQLite provider. Create AppDbContext and register in DI. Connection string Data Source=challenge.db.| Not Started|
|FR003| Domain Models| Implement User, Challenge, Membership, ProgressEntry with required fields and relationships (User↔Membership↔Challenge; Challenge↔ProgressEntry).| Not Started|
|FR004| Migrations & Seeding| Create initial migration; apply via CLI. On startup (Dev), seed: 1–2 users, 1 public challenge (status open), and a sample membership.| Not Started|
|FR005| Auth: Register & Login| Endpoints: POST /auth/register, POST /auth/login returning JWT. Store DisplayName and Email. GET /auth/me returning current user.| Not Started|
|FR006| Challenges: Create & Read| Endpoints: POST /challenges, GET /challenges?visibility=public&status=(open).| Not Started|
|FR007| Challenge State Transitions| Owner-only actions: POST /challenges/{id}:start (open→running), POST /challenges/{id}:complete (running→completed). Validate date window.| Not Started|
|FR008| Memberships: Join/Leave| POST /memberships { challengeId } to join (auto-active if public), DELETE /memberships/{id} to leave. Owner can approve pending (private) via PATCH /memberships/{id}.| Not Started|
|FR009| Progress Logging| POST /progress-entries { challengeId, amount, note?, loggedAt? }. Rules: amount > 0, loggedAt within challenge window, max 1 entry per user per challenge per day.| Not Started|
|FR010| Progress Management (Edit/Delete)| PATCH /progress-entries/{id} and DELETE /progress-entries/{id} for the owner of the entry; edits allowed within 24h of creation.| Not Started|
|FR011| Leaderboard (Computed)| GET /leaderboards/challenges/{id}?period=total returns top participants by total progress. Server computes from ProgressEntry (no writes).| Not Started|
|FR012| DTOs & Validation| Define request/response DTOs under Dtos/*. Use attributes or a validation filter. Return RFC 7807 ProblemDetails (400) on validation errors.| Not Started|
|FR013| Error Handling| Global exception handler (UseExceptionHandler) returning ProblemDetails; no stack traces in responses.| Not Started|
|FR014| Project Structure (API)| Follow layered directories: Api/ (Endpoints/Filters/Middleware), Application/ (Interfaces/Services), Infrastructure/ (Data, Migrations), Models/, Dtos/, Common/. Keep Api thin.| Not Started|
|FR015| Observability Basics| Add /health (liveness) and /ready (DB connectivity/migrations).| Not Started|
|FR016| Rate Limiting (Writes)| Configure limiter: Progress POST = 10/min per user; other POSTs = 5/min. Exempt health/readiness.| Not Started|
|FR017| Frontend Bootstrap| Vite + React 19 + TypeScript. Env var VITE_API_BASE_URL. Router + Query client setup.| Not Started|
|FR018| Frontend Structure| Use provided folders: actions, components, contexts, data, layouts, pages, utils, types, app.tsx. Implement minimal files to meet flows.| Not Started|
|FR019| Auth Flow (FE)| /login page posts to API, stores JWT (memory or localStorage). Auth context exposes { user, token, login, logout }. Protect private routes.| Not Started|
|FR020| Dashboard (FE)| / lists: My Challenges (joined) and Discover (public/open). Uses data loaders (GET) only.| Not Started|
|FR021| Challenge Detail (FE)| /challenges/:id shows challenge info, members, today’s progress, small leaderboard. Actions: Join/Leave; Log Progress (form).| Not Started|
|FR022| Create Challenge (FE)| /create form with zod validation → POST create challenge → redirect to detail.| Not Started|
|FR023| Error UX (FE)| Map ProblemDetails (title, errors) to field messages/toasts. Optimistically update today’s progress on success (revert on error).| Not Started|
|FR024| Docker Ready| Provide Dockerfile for API (multi-stage) and optional Compose (API + SQLite volume). FE can run via Vite; containerization optional this week.| Not Started|

# How to use

clone repo

......