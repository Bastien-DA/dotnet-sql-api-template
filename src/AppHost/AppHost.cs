var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgWeb();

var appdb = postgres.AddDatabase("appdb");

var migrations = builder.AddDotnetProject("migrations", "../MigrationService/MigrationService.csproj")
    .WithReference(appdb)
    .WaitFor(appdb);

builder.AddDotnetProject("api", "../Api/Api.csproj")
    .WithReference(appdb)
    .WaitForCompletion(migrations);

builder.Build().Run();