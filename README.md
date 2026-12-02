
# Warehouse Management System

A lightweight warehouse management application for product management,
stock in/out operations, and stock transaction history.

## Features

- Product management (CRUD)
- Stock in
- Stock out
- Stock transaction history
- Stock quantity tracking

## Tech Stack

| Layer | Technology |
| --- | --- |
| Backend | ASP.NET Core Web API (.NET 10) |
| Frontend | React, TypeScript, Vite |
| Database | Microsoft SQL Server |
| ORM | Entity Framework Core |
| Containerization | Docker Compose |

## Requirements

Make sure the following tools are installed:

- [Git](https://git-scm.com/)
- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) (20.19+ or 22.12+)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/) with Docker Compose

For Node.js compatibility, see the [Vite requirements](https://vite.dev/guide/).

## Getting Started

The following instructions use PowerShell.

### 1. Clone the Repository

```powershell
git clone https://github.com/arrkpong/warehouse-management-system.git
cd warehouse-management-system
```

### 2. Configure Environment Variables

Create a local environment file from the provided example:

```powershell
Copy-Item .env.example .env
```

Open `.env` and set `MSSQL_SA_PASSWORD` to a strong password.

Use the same password when configuring the backend connection string.

The `.env` file contains local configuration and must not be committed
to version control.

### 3. Start SQL Server

Make sure Docker Desktop is running.

From the project root, run:

```powershell
docker compose up -d sqlserver
```

Check the container status:

```powershell
docker compose ps
```

Monitor SQL Server startup logs:

```powershell
docker compose logs -f sqlserver
```

Wait until SQL Server is ready for client connections, then press
`Ctrl+C` to exit the log viewer.

### 4. Set Up the Backend

Open a terminal from the project root:

```powershell
cd backend.api
```

Restore NuGet dependencies:

```powershell
dotnet restore
```

Restore local .NET tools:

```powershell
dotnet tool restore
```

Configure the database connection string using .NET User Secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1,1434;Database=WarehouseDb;User Id=sa;Password=REPLACE_WITH_MSSQL_SA_PASSWORD;Encrypt=True;TrustServerCertificate=True;"
```

Replace `REPLACE_WITH_MSSQL_SA_PASSWORD` with the password configured
in `.env`.

Apply database migrations:

```powershell
dotnet ef database update
```

Start the API:

```powershell
dotnet run --launch-profile http
```

The API is available at:

- API: http://localhost:5000
- OpenAPI: http://localhost:5000/openapi/v1.json

The OpenAPI document is available in the Development environment.

### 5. Set Up the Frontend

Open a second terminal from the project root:

```powershell
cd frontend.web
```

Install dependencies using the lock file:

```powershell
npm ci
```

Start the development server:

```powershell
npm run dev
```

Open the URL printed by Vite, usually:

http://localhost:5173

Vite proxies `/api` requests to the backend API on port `5000`.

## Local Services

| Service | Address |
| --- | --- |
| Frontend | http://localhost:5173 |
| Backend API | http://localhost:5000 |
| OpenAPI | http://localhost:5000/openapi/v1.json |
| SQL Server | 127.0.0.1,1434 |

## API Endpoints

| Method | Endpoint | Description |
| --- | --- | --- |
| GET | `/api/products` | List products |
| GET | `/api/products/{id}` | Get a product by ID |
| POST | `/api/products` | Create a product |
| PUT | `/api/products/{id}` | Update a product |
| DELETE | `/api/products/{id}` | Delete a product with zero stock and no transaction history |
| POST | `/api/stock/in` | Receive stock |
| POST | `/api/stock/out` | Issue stock |
| GET | `/api/stock/transactions` | View stock transaction history |

Example API requests are available in:

`backend.api/Warehouse.Api.http`

## Stop the Application

Stop the frontend and backend development servers by pressing
`Ctrl+C` in their respective terminals.

To stop SQL Server, run the following command from the project root:

```powershell
docker compose down
```

The named database volume is preserved, so existing data remains
available the next time SQL Server starts.

## Reset the Database

To remove the SQL Server container and its database volume:

```powershell
docker compose down -v
```

**Warning:** This permanently deletes the local database data stored
in the project's Docker volume.

After restarting SQL Server, run `dotnet ef database update` again
to recreate the database schema.

## Troubleshooting

### SQL Server Connection Failed

- Make sure Docker Desktop is running.
- Verify that the SQL Server container is running.
- Wait until SQL Server is ready for client connections.
- Verify that the connection string uses port `1434`.
- Verify that the password in User Secrets matches the SQL Server password.

Check the container logs:

```powershell
docker compose logs sqlserver
```

### Entity Framework CLI Not Found

From the `backend.api` directory, restore local .NET tools:

```powershell
dotnet tool restore
```

### Backend Dependencies Missing

From the `backend.api` directory, restore NuGet packages:

```powershell
dotnet restore
```

### Frontend Dependencies Missing

From the `frontend.web` directory, install dependencies:

```powershell
npm ci
```

### Frontend Cannot Connect to the API

- Make sure the backend API is running.
- Verify that the API is available at `http://localhost:5000`.
- Verify the proxy configuration in `vite.config.ts`.

## Security Notes

- Never commit `.env` files containing credentials.
- Store local backend credentials using .NET User Secrets.
- Do not hardcode passwords or connection strings containing credentials
  in source code.
- The current database configuration is intended for local development.
- Use dedicated database accounts and trusted certificates in production.
