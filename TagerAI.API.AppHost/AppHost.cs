var builder = DistributedApplication.CreateBuilder(args);

var sqlServer = builder.AddSqlServer("sqlserver")
    .AddDatabase("DefaultConnection");

builder.AddProject<Projects.TagerAI_API>("tagerai-api")
    .WithReference(sqlServer)
    .WaitFor(sqlServer);

builder.Build().Run();
