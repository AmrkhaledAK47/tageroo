var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("tagerai-postgres")
    .WithEndpoint(port: 6666, targetPort: 5432, name: "tcp-host", isProxied: false)
    .WithDataVolume("tagerai-postgres-data")
    .WithPgAdmin();

var database = postgres.AddDatabase("DefaultConnection");

var mailpit = builder.AddContainer("mailpit", "axllent/mailpit")
    .WithHttpEndpoint(
        port: 8025,
        targetPort: 8025,
        name: "ui")
    .WithEndpoint(
        port: 1025,
        targetPort: 1025,
        name: "smtp");

builder.AddProject<Projects.TagerAI_API>("tagerai-api")
    .WithReference(database)
    .WaitFor(database);
builder.Build().Run();

