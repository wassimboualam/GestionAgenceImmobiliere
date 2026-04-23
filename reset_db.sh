dotnet ef database drop --force --context AppDbContext
dotnet ef migrations remove --context AppDbContext
dotnet ef migrations add InitialCreate --context AppDbContext
dotnet ef database update --context AppDbContext