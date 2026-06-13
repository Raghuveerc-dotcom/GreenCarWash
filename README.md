# GreenCarWash — On-Demand Car Wash API

A **.NET 10** ASP.NET Core Web API for managing an on-demand car wash service. Handles user authentication, booking, payments (Razorpay + mock), notifications, and admin reporting.

---

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Runtime | .NET 10 |
| Framework | ASP.NET Core Web API |
| Database | SQL Server + Entity Framework Core 8 |
| Auth | ASP.NET Core Identity + JWT Bearer |
| Payments | Razorpay SDK (or Mock for testing) |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| Docs | Swagger / Swashbuckle |
| Logging | Serilog (file + console) |
| Testing | NUnit + Moq + EF Core InMemory |

## Project Structure

```
GreenCarWash.sln
├── GreenCarWash/                  # Main Web API project
│   ├── Controllers/               # API endpoints
│   ├── Data/                      # DbContext, Migrations, RoleSeeder
│   ├── Exceptions/                # Custom exceptions
│   ├── Extensions/                # DI registration, Swagger config
│   ├── Middleware/                # Exception handling, request logging
│   ├── Models/                    # Entities, DTOs, Enums, ApiResponse
│   ├── Repositories/              # Data access layer
│   ├── Services/                  # Business logic layer
│   ├── Utilities/                 # JWT token generator
│   ├── Program.cs                 # App entry point
│   └── appsettings.json           # Configuration (gitignored)
│
└── tests/
    └── GreenCarWash.Tests/        # NUnit unit tests
        ├── Controllers/
        ├── Services/
        └── Repositories/
```

## Features

- **Authentication & Authorization** — Register, login, JWT tokens, role-based access (Admin, Customer, Washer)
- **Booking Management** — Create, update, track bookings with add-ons and service plans
- **Payment Gateway** — Razorpay integration for live payments; Mock mode for development/testing
- **Notifications** — Email alerts (SMTP) and in-app notifications
- **Washer Management** — Assign washers to bookings, track status
- **Admin Dashboard** — Reports, analytics, user management, promo codes
- **Reviews & Ratings** — Customers can review completed wash services
- **Promo Codes** — Discount codes (percentage or fixed amount)
- **Swagger UI** — Interactive API documentation at `/swagger`

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (LocalDB, Express, Developer, or full edition)
- (Optional) [Visual Studio 2022](https://visualstudio.microsoft.com/) or any C# IDE

## Setup & Run

### 1. Clone the repository

```bash
git clone <repo-url>
cd "on demand car wash"
```

### 2. Configure the connection string and secrets

Copy the example config file (do **not** edit `appsettings.json` directly — it's gitignored for security):

```bash
cp GreenCarWash/appsettings.Example.json GreenCarWash/appsettings.json
```

Then edit `GreenCarWash/appsettings.json` with your own values:

| Setting | Description |
|---------|-------------|
| `ConnectionStrings:DefaultConnection` | Your SQL Server connection string |
| `JwtSettings:Secret` | Any string **at least 32 characters** long |
| `SmtpSettings:*` | SMTP credentials (e.g., Gmail App Password) |
| `Razorpay:KeyId` | Your Razorpay API key (optional — use "Mock" to skip) |
| `Razorpay:KeySecret` | Your Razorpay API secret |

> **Security**: `appsettings.json` is excluded from Git via `.gitignore`. Always use the example file as a template and keep real secrets local.

### 3. Restore packages

```bash
dotnet restore
```

### 4. Apply database migrations

The database and tables will be created automatically:

```bash
dotnet ef database update --project GreenCarWash
```

> If you don't have the `dotnet-ef` tool installed, run:
> ```bash
> dotnet tool install --global dotnet-ef
> ```

### 5. Run the application

```bash
dotnet run --project GreenCarWash
```

The API starts at:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger UI**: `http://localhost:5000/swagger`

### 6. Run tests

```bash
dotnet test tests\GreenCarWash.Tests\GreenCarWash.Tests.csproj
```

## Payment Modes

The payment provider is configured in `appsettings.json`:

```json
"PaymentGateway": {
  "Provider": "Razorpay"   // or "Mock"
}
```

- **Razorpay** — Live payment processing via Razorpay API (requires valid API keys)
- **Mock** — Simulates payment responses for development without real charges

## Environment Variables (Alternative to appsettings.json)

For CI/CD or production deployments, you can override settings with environment variables. The app uses the standard .NET configuration hierarchy — environment variables take precedence over `appsettings.json`.

Example (PowerShell):

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=...;Database=GreenCarWashDb;..."
$env:JwtSettings__Secret = "your-32-char-secret"
$env:Razorpay__KeyId = "rzp_live_..."
$env:Razorpay__KeySecret = "your-secret"
dotnet run --project GreenCarWash
```

## API Endpoints (Main)

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/register` | Register a new user |
| POST | `/api/auth/login` | Login & get JWT token |
| GET | `/api/booking` | List bookings (filtered by role) |
| POST | `/api/booking` | Create a booking |
| POST | `/api/payment/create-order` | Create a Razorpay order |
| POST | `/api/payment/verify` | Verify Razorpay payment |
| GET | `/api/admin/reports` | Admin reports & analytics |

Full API docs available at `/swagger` when the app is running.

## Default Roles

The app seeds three roles on startup:

- **Admin** — Full access to all endpoints
- **Customer** — Can book washes, view own bookings, leave reviews
- **Washer** — Can view assigned bookings, update status
