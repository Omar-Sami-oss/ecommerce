# North & Pine Ecommerce

A full-stack ecommerce project with a Next.js storefront and an ASP.NET Core Web API.

## Structure

- `frontend/` — Next.js 16, React 19, and Tailwind CSS 4 storefront
- `backend/` — ASP.NET Core 9 Web API, EF Core, SQL Server, Identity, and JWT
- `docker-compose.yml` — local SQL Server and API containers

## Prerequisites

- Node.js and npm
- .NET 9 SDK
- Docker Desktop, when using Docker Compose
- SQL Server, as an alternative to Docker

## Local setup

### 1. Start SQL Server

Docker Desktop is not installed or available on `PATH` in the current environment. On a machine with Docker:

```powershell
docker compose up -d sqlserver
```

Alternatively, update `backend/Ecommerce.Api/appsettings.Development.json` with a local SQL Server connection string.

### 2. Start the API

```powershell
cd backend
 dotnet run --project Ecommerce.Api
```

The API will apply EF Core migrations at startup. Swagger is available in development at `/swagger` and health status at `/health`.

API: `http://localhost:5065`

### 3. Start the frontend

```powershell
cd frontend
Copy-Item .env.example .env.local
npm install
npm run dev
```

Frontend: `http://localhost:3000`

## Verification

```powershell
cd backend
dotnet build Ecommerce.sln
dotnet test Ecommerce.sln

cd ../frontend
npm run lint
npm run build
```

## Docker

With Docker Desktop available:

```powershell
docker compose up --build
```

The API container uses SQL Server from Compose and is exposed on `http://localhost:5065`. SQL Server is exposed on port `1433`.

## Implemented foundations

- EF Core SQL Server entities for categories, products, carts, orders, and order items
- Identity users and Admin/Customer roles
- JWT registration, login, and current-user endpoints
- Public catalog and category endpoints
- Admin-authorized product creation
- Authenticated cart operations
- Transactional checkout and stock reduction
- Customer order history
- EF Core migrations and seed data
- Next.js storefront, product detail, login, register, cart, checkout, and admin route shells

## Security notes

- Replace all development JWT keys and SQL Server passwords before deployment.
- Keep `.env.local`, database credentials, and signing keys out of Git.
- Use HTTPS and a production secret store in deployment.
- The frontend stores an access token in local storage in this initial implementation; move to secure refresh cookies before production.
