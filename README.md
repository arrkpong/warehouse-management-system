# Warehouse Management System

A small warehouse app with product CRUD, stock in/out, and transaction history.

## Requirements

- .NET 10 SDK
- Node.js 20.19+ or 22.12+ ([Vite requirement](https://vite.dev/guide/))
- Docker Desktop with Docker Compose

## Setup

Clone the project and create a local environment file:

```powershell
git clone https://github.com/arrkpong/warehouse-management-system.git
cd warehouse-management-system
Copy-Item .env.example .env
```

Set `MSSQL_SA_PASSWORD` in `.env` to a strong password. Use the same password in the backend connection string below.

Start SQL Server from the project root:

```powershell
docker compose up -d sqlserver
```

## Run the API

Open a terminal in `backend.api` and configure the connection string in .NET user secrets:

```powershell
cd backend.api
dotnet tool restore
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1,1434;Database=WarehouseDb;User Id=sa;Password=REPLACE_WITH_MSSQL_SA_PASSWORD;Encrypt=True;TrustServerCertificate=True;"
dotnet ef database update
dotnet run --launch-profile http
```

The API runs at `http://localhost:5000`. Its OpenAPI document is available at `http://localhost:5000/openapi/v1.json` in Development.

## Run the web app

Open a second terminal in `frontend.web`:

```powershell
cd frontend.web
npm ci
npm run dev
```

Open the URL printed by Vite, usually `http://localhost:5173`. Vite forwards `/api` requests to the API on port `5000`.

## Main API routes

| Method | Route | Purpose |
| --- | --- | --- |
| GET | `/api/products` | List products |
| GET | `/api/products/{id}` | Get one product |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product with zero stock and no history |
| POST | `/api/stock/in` | Receive stock |
| POST | `/api/stock/out` | Issue stock |
| GET | `/api/stock/transactions` | View stock history |

Example requests are in `backend.api/Warehouse.Api.http`.

## Stop SQL Server

From the project root:

```powershell
docker compose down
```

The named database volume remains so data is available the next time SQL Server starts. The `.env` file is ignored by Git; do not commit it.
