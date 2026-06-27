var builder = DistributedApplication.CreateBuilder(args);

var postgres = builder.AddPostgres("tagerai-postgres")
    .WithDataVolume("tagerai-postgres-data")
    .WithPgAdmin();

builder.AddProject<Projects.TagerAI_API>("tagerai-api")
    .WithReference(postgres)
    .WaitFor(postgres);
builder.Build().Run();
