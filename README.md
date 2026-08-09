# FixFlow

A maintenance ticket tracker built as a single Blazor Server app. Reporters submit issues (e.g. a broken heater or a leaking pipe); Staff triage, assign, and resolve them. Status changes push live to anyone viewing the ticket via SignalR — no page refresh needed.

## Stack

- **Blazor Server** (.NET 10) with direct EF Core access — no separate API layer, no DTOs
- **EF Core + SQL Server** for persistence
- **ASP.NET Core Identity** for auth, with two roles: `Reporter` and `Staff`
- **SignalR** for live ticket updates

## Prerequisites

- .NET 10 SDK
- Docker (for SQL Server)
- If `dotnet --list-runtimes` doesn't show `Microsoft.AspNetCore.App`, install the ASP.NET Core Runtime — `dotnet-ef` needs it, not just the base .NET runtime.

## Running it locally

1. **Start SQL Server** (runs in the background, data persists in a named volume):

   ```bash
   docker compose up -d db
   ```

   Wait for it to report healthy: `docker compose ps`

2. **Apply EF Core migrations** (creates the `FixFlowDb` database and schema):

   ```bash
   dotnet ef database update
   ```

3. **Run the app**:

   ```bash
   dotnet run
   ```

   It listens on `http://localhost:5074` (see `Properties/launchSettings.json`).

The connection string in [appsettings.json](appsettings.json) already matches the `docker-compose.yml` SQL Server container (`localhost,1433`, sa password `FixFlow@123`) — no extra config needed for local dev.

## Demo accounts

- **Reporter**: register a new account at `/Account/Register` (any email/password) — new signups are automatically placed in the `Reporter` role. You'll need to confirm the account via the link shown on the confirmation page (there's no real email sender configured, so the app just displays the link directly).
- **Staff**: a fixed account is seeded automatically the first time the app starts:
  - Email: `staff@fixflow.local`
  - Password: `Staff@12345`

## Walking through the app

1. Register/log in as a Reporter, go to **Submit Ticket**, and file an issue.
2. It shows up under **My Tickets** with status `Submitted`.
3. Log in as Staff (a separate browser/incognito window works well for demoing both sides at once) and open **Staff Queue** — the ticket is listed there too.
4. Click into the ticket, assign a technician, set a priority, and change its status. Marking it `Resolved` requires resolution notes.
5. Switch back to the Reporter's tab: the ticket's status updates live, with no refresh, and the full status history is visible on the ticket detail page.

## Project structure

- `Models/` — `Ticket`, `TicketStatusHistory`, enums (`TicketCategory`, `TicketStatus`, `TicketPriority`)
- `Data/` — `ApplicationDbContext`, `ApplicationUser`, EF Core migrations
- `Services/TicketService.cs` — all ticket CRUD/query logic, called directly from Razor components
- `Services/TicketHubService.cs` / `Hubs/TicketHub.cs` — SignalR broadcast wrapper and hub
- `Components/Pages/Tickets/` — `SubmitTicket`, `MyTickets`, `StaffQueue`, `TicketDetail`
- `Components/Account/` — scaffolded Identity UI (login, register, manage account)

