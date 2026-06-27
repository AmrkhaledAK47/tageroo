var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("tagerai-postgres")
    .WithEndpoint(port: 6666, targetPort: 5432, name: "tcp-host", isProxied: false)
    .WithDataVolume("tagerai-postgres-data")
    .WithPgAdmin();

var database = postgres.AddDatabase("DefaultConnection");

builder.AddProject<Projects.TagerAI_API>("tagerai-api")
    .WithReference(database)
    .WaitFor(database);
builder.Build().Run();
