using Aspire.Hosting.ApplicationModel;
using Azure.Provisioning.AppContainers;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddAzureContainerAppEnvironment("tagerai-dev-environment");

var postgres = builder.AddAzurePostgresFlexibleServer("tagerai-postgres");

if (builder.ExecutionContext.IsPublishMode)
{
    var postgresUsername = builder.AddParameter("postgres-username");
    var postgresPassword = builder.AddParameter("postgres-password", secret: true);
    postgres.WithPasswordAuthentication(postgresUsername, postgresPassword);
}
else
{
    postgres.RunAsContainer(container => container
        .WithImage("pgvector/pgvector", "pg17")
        .WithEndpoint("tcp", endpoint =>
        {
            endpoint.Port = 6666;
            endpoint.TargetPort = 5432;
            endpoint.IsProxied = false;
        })
        .WithDataVolume("tagerai-postgres-data")
        .WithPgAdmin());
}

var database = postgres.AddDatabase("DefaultConnection");

var mailpit = builder.AddContainer("mailpit", "axllent/mailpit")
    .WithHttpEndpoint(port: 8025, targetPort: 8025, name: "ui")
    .WithEndpoint(port: 1025, targetPort: 1025, name: "smtp")
    .WithExternalHttpEndpoints()
    .PublishAsAzureContainerApp((_, app) =>
    {
        app.Template.Scale = SingleReplicaScale();
    });

var api = builder.AddProject<Projects.TagerAI_API>("tagerai-api")
    .WithReference(database)
    .WithReference(mailpit.GetEndpoint("smtp"))
    .WithEnvironment("ASPNETCORE_ENVIRONMENT", builder.Environment.EnvironmentName)
    .WithEnvironment("Email__Host", mailpit.GetEndpoint("smtp").Property(EndpointProperty.Host))
    .WithEnvironment("Email__Port", mailpit.GetEndpoint("smtp").Property(EndpointProperty.Port))
    .WaitFor(database)
    .WaitFor(mailpit)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/alive")
    .PublishAsAzureContainerApp((_, app) =>
    {
        app.Template.Scale = SingleReplicaScale();
    });

if (builder.ExecutionContext.IsPublishMode)
{
    var jwtSecret = builder.AddParameter("jwt-secret", secret: true);
    var instagramAppId = builder.AddParameter("instagram-app-id");
    var instagramAppSecret = builder.AddParameter("instagram-app-secret", secret: true);
    var instagramCallbackUrl = builder.AddParameter("instagram-callback-url");
    var frontendOrigin = builder.AddParameter("frontend-origin");
    var frontendCompletionUrl = builder.AddParameter("frontend-completion-url");
    var webhookVerifyToken = builder.AddParameter("instagram-webhook-verify-token", secret: true);
    var tokenEncryptionKey = builder.AddParameter("instagram-token-encryption-key", secret: true);
    var mailpitUiAuth = builder.AddParameter("mailpit-ui-auth", secret: true);
    var azureBlobConnection = builder.AddParameter("azure-blob-connection", secret: true);
    var aiProviderApiKey = builder.AddParameter("ai-provider-api-key", secret: true);
    var aiProviderEndpoint = builder.AddParameter("ai-provider-endpoint");
    var orchestratorDeployment = builder.AddParameter("ai-deployment-orchestrator");
    var orderAgentDeployment = builder.AddParameter("ai-deployment-order-agent");
    var customerReplyAgentDeployment = builder.AddParameter("ai-deployment-customer-reply-agent");
    var merchantTasksAgentDeployment = builder.AddParameter("ai-deployment-merchant-tasks-agent");
    var memoryAgentDeployment = builder.AddParameter("ai-deployment-memory-agent");

    mailpit.WithEnvironment("MP_UI_AUTH", mailpitUiAuth);

    api.WithEnvironment("JwtSettings__SecretKey", jwtSecret)
        .WithEnvironment("Instagram__AppId", instagramAppId)
        .WithEnvironment("Instagram__AppSecret", instagramAppSecret)
        .WithEnvironment("Instagram__CallbackUrl", instagramCallbackUrl)
        .WithEnvironment("Instagram__FrontendCompletionUrl", frontendCompletionUrl)
        .WithEnvironment("Instagram__WebhookVerifyToken", webhookVerifyToken)
        .WithEnvironment("Instagram__TokenEncryptionKey", tokenEncryptionKey)
        .WithEnvironment("Cors__AllowedOrigins__0", frontendOrigin)
        .WithEnvironment("Email__FrontendBaseUrl", frontendOrigin)
        .WithEnvironment("ConnectionStrings__AzureBlobStorage", azureBlobConnection)
        .WithEnvironment("AiProvider__Endpoint", aiProviderEndpoint)
        .WithEnvironment("AiProvider__ApiKey", aiProviderApiKey)
        .WithEnvironment("AiProvider__DeploymentNames__orchestrator", orchestratorDeployment)
        .WithEnvironment("AiProvider__DeploymentNames__order-agent", orderAgentDeployment)
        .WithEnvironment("AiProvider__DeploymentNames__customer-reply-agent", customerReplyAgentDeployment)
        .WithEnvironment("AiProvider__DeploymentNames__merchant-tasks-agent", merchantTasksAgentDeployment)
        .WithEnvironment("AiProvider__DeploymentNames__memory-agent", memoryAgentDeployment);
}

builder.Build().Run();

static ContainerAppScale SingleReplicaScale() => new()
{
    MinReplicas = 1,
    MaxReplicas = 1
};

