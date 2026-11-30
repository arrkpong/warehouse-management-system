dotnet new webapi -n Warehouse.Api -o backend.api --use-controllers --framework net10.0

dotnet add package Microsoft.EntityFrameworkCore.SqlServer

dotnet add package Microsoft.EntityFrameworkCore.Design

dotnet new tool-manifest

dotnet tool install dotnet-ef

dotnet user-secrets init

dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=127.0.0.1,1433;Database=WarehouseDb;User Id=sa;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=True;"

dotnet ef migrations add InitialCreate

dotnet ef database update
