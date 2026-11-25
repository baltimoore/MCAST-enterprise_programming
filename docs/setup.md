# 00

```
dotnet restore
dotnet build
```

# 01

update the connection string within `Frontend/appsettings.json`

**Take note:** by default, the assumption is the database is PostgreSQL
```
{
  "ConnectionStrings": {
    "ConReference": "Host=localhost;Port=5432;Database=events;Username=your_user;Password=your_password"
  }
}
```

# 02

Tools > NuGet Package Manager > Packet manager console
In the console, above the tab, select Default project as DataAccess
```
Add-Migration InitialMigration -Context EventDbContext -StartupProject Frontend
Update-Database -Context EventDbContext -StartupProject Frontend
```