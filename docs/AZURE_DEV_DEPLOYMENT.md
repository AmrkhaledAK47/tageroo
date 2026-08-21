# Azure Developer Deployment With Aspire

This guide deploys TagerAI to one shared Azure development environment by using the Aspire AppHost and Azure DevOps. It is intentionally a development deployment. It enables migrations, seed data, Scalar, mock webhook support, Mailpit, and other developer-facing behavior.

Do not use this environment for real customer data or promote it directly to production.

## 1. What Gets Deployed

```mermaid
flowchart LR
    Dev[dev or main push] --> ADO[Azure DevOps pipeline]
    ADO --> Aspire[aspire deploy]
    Aspire --> ACR[Azure Container Registry]
    Aspire --> ACA[Azure Container Apps environment]
    Aspire --> PG[Azure PostgreSQL Flexible Server]
    Aspire --> KV[Azure Key Vault]
    ACA --> API[TagerAI API, one replica]
    ACA --> Mailpit[Mailpit, one replica]
    API --> PG
    API -->|internal SMTP| Mailpit
    Meta[Meta webhooks and OAuth] -->|stable HTTPS URL| API
    Browser[Developer Angular app] -->|HTTPS and SignalR| API
```

Aspire provisions and connects:

- An Azure Container Apps environment.
- An Azure Container Registry used for the API image.
- A managed identity and required role assignments.
- A Log Analytics workspace and Aspire Dashboard.
- Azure Database for PostgreSQL Flexible Server.
- A Key Vault used by the generated PostgreSQL infrastructure.
- One public API Container App.
- One Mailpit Container App with a public HTTPS UI and internal SMTP endpoint.

Aspire, rather than `azure-pipelines.yml`, owns this topology. There is no project Dockerfile and there are no manual ACR commands.

## 2. Local and Azure Behavior

The same AppHost supports both modes.

| Resource | Local `aspire run` | Azure `aspire deploy` |
|---|---|---|
| PostgreSQL | Docker container with a named volume | PostgreSQL Flexible Server |
| pgAdmin | Local helper container | Not deployed |
| Mailpit | Local container on ports 8025 and 1025 | Container App with protected public UI |
| API | Local project process | Container App built by Aspire |
| Configuration | API settings and user secrets | AppHost parameters supplied by Azure DevOps |
| Migrations and seed | Enabled in Development | Enabled in Development |

Deployment parameters are created only when the AppHost runs in publish/deploy mode. Local developers do not have to populate Azure DevOps parameter names to run the application.

## 3. Development Limitations

- The API is fixed to one replica because SignalR uses its in-memory lifetime manager and the hosted delivery workers are not distributed through Redis.
- Migrations and seeding run when the API starts. This is acceptable for the single-replica development environment only.
- The database connection uses the PostgreSQL administrator credentials generated from the supplied parameters. This does not represent the final production migration/runtime identity split.
- Azure PostgreSQL permits connections from Azure services through its generated firewall rule.
- Mailpit contains test emails and is protected only with development basic authentication.
- The Development environment exposes Scalar and the mock webhook controller.
- The repository currently contains known seed accounts and development data.

## 4. Prerequisites

You need:

- An Azure subscription.
- Permission to create a resource group or an administrator who can create it for you.
- An Azure DevOps organization and project containing this repository.
- Permission to create pipelines, service connections, environments, and variable groups.
- A Meta developer application configured for Instagram API with Instagram Login.
- For local verification: .NET 10 SDK, Docker Desktop, Azure CLI, and Aspire CLI.

The repository pins the .NET SDK in `global.json` and pins Aspire CLI and EF CLI in `.config/dotnet-tools.json`.

Verify local tools:

```powershell
dotnet --version
dotnet tool restore
dotnet tool run aspire --version
docker version
az version
```

Official references:

- [Aspire deployment to Azure](https://aspire.dev/deployment/azure/)
- [Aspire deployment to Azure Container Apps](https://aspire.dev/deployment/azure/container-apps/)
- [Aspire external parameters](https://aspire.dev/fundamentals/external-parameters/)
- [Azure DevOps workload identity service connections](https://learn.microsoft.com/en-us/azure/devops/pipelines/library/add-devops-entra-service-connection?view=azure-devops)
- [Mailpit HTTP authentication](https://mailpit.axllent.org/docs/configuration/http/)

## 5. Register Azure Providers

An Azure subscription administrator should run this once:

```powershell
az login
az account set --subscription "<subscription-id>"

az provider register --namespace Microsoft.App
az provider register --namespace Microsoft.ContainerRegistry
az provider register --namespace Microsoft.OperationalInsights
az provider register --namespace Microsoft.DBforPostgreSQL
az provider register --namespace Microsoft.KeyVault
az provider register --namespace Microsoft.ManagedIdentity
```

Check registration:

```powershell
az provider show --namespace Microsoft.App --query registrationState -o tsv
az provider show --namespace Microsoft.DBforPostgreSQL --query registrationState -o tsv
```

Wait until both return `Registered`.

## 6. Create the Resource Group

Use one resource group for the complete shared development environment:

```powershell
$SubscriptionId = "<subscription-id>"
$Location = "<azure-region>"
$ResourceGroup = "rg-tagerai-dev"

az account set --subscription $SubscriptionId
az group create --name $ResourceGroup --location $Location
```

Good region examples include `westeurope`, `northeurope`, or another region approved for the team. PostgreSQL and Container Apps must be available in the selected region.

Do not manually create ACR, Container Apps, PostgreSQL, Key Vault, or Log Analytics. Aspire creates them from `AppHost.cs`.

## 7. Create the Azure DevOps Service Connection

In Azure DevOps:

1. Open **Project settings**.
2. Select **Service connections**.
3. Select **New service connection**.
4. Choose **Azure Resource Manager**.
5. Choose **Workload identity federation**. Do not use a client secret.
6. Select the Azure subscription.
7. Scope the connection to `rg-tagerai-dev`.
8. Name it, for example, `sc-tagerai-azure-dev`.
9. Save it and authorize only the TagerAI pipeline.

The service connection identity requires:

- `Contributor` on the development resource group.
- `Role Based Access Control Administrator` on the development resource group.

The second role is required because Aspire provisions managed identities and role assignments for ACR, Key Vault, and deployed resources. It does not grant permission to edit the subscription outside this resource group.

Assign the roles from Azure Portal:

1. Open `rg-tagerai-dev`.
2. Open **Access control (IAM)**.
3. Add each role assignment.
4. Select the enterprise application/service principal used by the service connection.

## 8. Create the Azure DevOps Environment

1. Open **Pipelines > Environments**.
2. Create an environment named `tagerai-dev`.
3. Open its **Approvals and checks**.
4. Add an **Exclusive lock** check.

The YAML uses `lockBehavior: sequential`. If `dev` and `main` are pushed close together, deployments wait for each other instead of changing the same resources concurrently.

## 9. Generate Development Secrets

Run this locally in PowerShell. Do not commit or paste the resulting values into source files.

```powershell
function New-RandomBase64([int]$ByteCount) {
    $bytes = [byte[]]::new($ByteCount)
    $rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
    try {
        $rng.GetBytes($bytes)
        return [Convert]::ToBase64String($bytes)
    }
    finally {
        $rng.Dispose()
    }
}

$JwtSecret = New-RandomBase64 64
$PostgresPassword = New-RandomBase64 36
$WebhookVerifyToken = New-RandomBase64 32
$MailpitPassword = New-RandomBase64 24
$NewTokenEncryptionKey = New-RandomBase64 32

"JWT: $JwtSecret"
"PostgreSQL: $PostgresPassword"
"Webhook verify token: $WebhookVerifyToken"
"Mailpit UI auth: developer:$MailpitPassword"
"New token encryption key: $NewTokenEncryptionKey"
```

### Token Encryption Key Warning

`Instagram:TokenEncryptionKey` must decode to exactly 32 bytes.

`Instagram:LongLivedTokenUrl` is non-secret configuration and defaults to `https://graph.instagram.com/access_token`. Do not derive it from the versioned `Instagram:GraphApiBaseUrl`; Meta's token exchange endpoint has a separate URL lifecycle.

The seeded Instagram channel currently contains an already protected token. To use that channel, copy the same encryption key that was used when that protected token was generated. Do not use `$NewTokenEncryptionKey` unless you also replace or reconnect every channel encrypted with the previous key.

Changing this key without re-encrypting channel tokens causes decryption failures in outbound messages, token refresh, webhook actions, and `mark_seen` processing.

## 10. Create the Variable Group

In Azure DevOps:

1. Open **Pipelines > Library**.
2. Create variable group `TagerAI-Azure-Dev`.
3. Add the variables below.
4. Mark every row identified as secret with the lock icon.
5. Grant the TagerAI pipeline permission to use the group.

| Variable | Secret | Initial value/example |
|---|---:|---|
| `AZURE_SERVICE_CONNECTION` | No | `sc-tagerai-azure-dev` |
| `ADO_ENVIRONMENT_NAME` | No | `tagerai-dev` |
| `Azure__SubscriptionId` | No | Azure subscription GUID |
| `Azure__Location` | No | `westeurope` |
| `Azure__ResourceGroup` | No | `rg-tagerai-dev` |
| `Azure__AllowResourceGroupCreation` | No | `false` |
| `Parameters__postgres_username` | No | `tageraiadmin` |
| `Parameters__postgres_password` | Yes | Generated PostgreSQL password |
| `Parameters__jwt_secret` | Yes | Generated JWT secret |
| `Parameters__instagram_app_id` | No | Meta application ID |
| `Parameters__instagram_app_secret` | Yes | Existing Meta application secret |
| `Parameters__instagram_callback_url` | No | Bootstrap placeholder described below |
| `Parameters__frontend_origin` | No | `http://localhost:4200` |
| `Parameters__frontend_completion_url` | No | `http://localhost:4200/settings/channels` |
| `Parameters__instagram_webhook_verify_token` | Yes | Generated verify token |
| `Parameters__instagram_token_encryption_key` | Yes | Existing 32-byte Base64 encryption key |
| `Parameters__mailpit_ui_auth` | Yes | `developer:<generated-password>` |

`Parameters__frontend_origin` also supplies `Storefront__BaseUrl` for M-21 product deep links. Before deploying product messages, set it to the public HTTPS frontend origin. `Storefront__CurrencyCode` defaults to `EGP` and `Storefront__ProductButtonTitle` defaults to `View product`; override them as Container App environment values only when the storefront contract changes.

The variable names deliberately match Aspire's configuration convention. For example, `Parameters__jwt_secret` supplies the AppHost parameter named `jwt-secret`.

The YAML must map secret pipeline variables into process environment variables because Azure DevOps does not automatically expose locked variables to child processes. The YAML contains references only, not values.

## 11. Bootstrap the Unknown API URL

Azure assigns the first Container Apps hostname during provisioning. Meta requires the exact callback URL, so the first setup uses two deployments.

Before the first deployment, set:

```text
Parameters__instagram_callback_url = https://placeholder.invalid/api/channels/instagram/callback
```

This is syntactically valid and allows the API configuration to start. It is not registered in Meta and OAuth must not be tested until the second deployment.

## 12. Create the Pipeline

The repository contains `/azure-pipelines.yml`.

In Azure DevOps:

1. Open **Pipelines**.
2. Select **New pipeline**.
3. Select the repository source.
4. Choose **Existing Azure Pipelines YAML file**.
5. Select `/azure-pipelines.yml`.
6. Save and run.
7. Authorize the service connection, variable group, and environment when prompted.

Pushes to both `dev` and `main` run validation and deploy the same development environment. Pull requests run validation only.

For Azure Repos, configure PR validation as a branch policy because Azure Repos does not rely on the YAML `pr` trigger:

1. Open **Repos > Branches**.
2. Open branch policies for `dev` and `main`.
3. Add a **Build validation** policy using this pipeline.
4. Require a successful validation before completion.

## 13. What the Pipeline Does

The validation stage:

```text
checkout
  -> install SDK from global.json
  -> restore pinned tools
  -> restore solution
  -> build Release
```

The deployment stage:

```text
AzureCLI@2 workload identity login
  -> expose Azure__* and Parameters__* values
  -> aspire deploy --environment Development --non-interactive --clear-cache
```

`aspire deploy` then:

1. Evaluates the AppHost.
2. Generates Azure infrastructure.
3. Provisions or updates the Azure resources.
4. Builds the API image.
5. Logs in to the Aspire-provisioned ACR.
6. Pushes the API image.
7. Updates the API and Mailpit Container Apps.
8. Prints the Aspire Dashboard, Mailpit, and API URLs.

`--clear-cache` prevents deployment parameters from being written to the temporary agent's Aspire state cache. Azure resources remain stable because they are deployed into the same resource group with the same AppHost resource model.

## 14. Finish the Meta Configuration

After the first pipeline succeeds, copy the public API URL from the deployment summary. You can also find it in Azure Portal under the API Container App's ingress page.

Assume the URL is:

```text
https://<generated-api-host>
```

Update the variable group:

```text
Parameters__instagram_callback_url = https://<generated-api-host>/api/channels/instagram/callback
```

In Meta Developer Dashboard configure:

```text
OAuth redirect URL:
https://<generated-api-host>/api/channels/instagram/callback

Webhook callback URL:
https://<generated-api-host>/api/webhooks/instagram

Webhook verify token:
the value of Parameters__instagram_webhook_verify_token

Webhook fields:
messages,messaging_seen
```

Run the Azure pipeline a second time. The API now starts with the real callback URL. The OAuth callback automatically subscribes the connected Instagram account to the configured webhook fields.

Meta can now reach the stable Azure URL directly. ngrok is no longer part of the shared development workflow.

## 15. Find the Deployed URLs

The `aspire deploy` summary prints:

- Aspire Dashboard URL.
- API URL.
- Mailpit URL.

You can also list resources:

```powershell
az containerapp list --resource-group rg-tagerai-dev --output table
az postgres flexible-server list --resource-group rg-tagerai-dev --output table
az acr list --resource-group rg-tagerai-dev --output table
```

Useful API URLs:

```text
https://<api-host>/alive
https://<api-host>/health
https://<api-host>/scalar/v1
https://<api-host>/openapi/v1.json
https://<api-host>/api
https://<api-host>/hubs/inbox
```

Open the Mailpit URL and sign in with the username/password stored in `Parameters__mailpit_ui_auth`.

## 16. Smoke Test the Developer Environment

### Infrastructure

1. Confirm the pipeline build has zero errors.
2. Confirm `/alive` returns a successful response.
3. Confirm `/health` returns a successful response.
4. Confirm the API and Mailpit Container Apps each have one replica.
5. Confirm PostgreSQL remains available after redeploying the API.

### Migration and Seed

1. Inspect API startup logs for completed EF migrations.
2. Confirm the EF migration history table contains the latest migrations.
3. Confirm seeded tenants, users, channels, conversations, messages, products, and orders exist.
4. Redeploy and confirm the runtime seed does not create duplicate rows.

The runtime development seed account includes:

```text
Email: admin-tenant@example.com
Password: Admin1234
```

This account is one reason the environment must never hold production data.

### Registration and Email

1. Register a new account through the API or local Angular application.
2. Open the Mailpit URL.
3. Find the confirmation email.
4. With the local Angular app running on port 4200, open the confirmation link.
5. Confirm the account and log in.
6. Repeat with forgot-password and reset-password.

### Instagram

1. Log in and obtain a tenant-selected JWT.
2. Call `POST /api/channels/instagram/connect`.
3. Open the returned authorization URL.
4. Complete OAuth with a Meta test user.
5. Confirm `GET /api/channels` reports the connected account.
6. Send a real inbound Instagram DM.
7. Confirm customer, conversation, message, and unread state are stored.
8. Send an outbound reply.
9. Confirm sent, delivered, and read status updates.
10. Call the conversation read endpoint and confirm the durable `mark_seen` action completes.

### SignalR

1. Connect to `https://<api-host>/hubs/inbox` with `access_token`.
2. Confirm `ReceiveMessage`, `MessageStatusChanged`, `ConversationRead`, and `ChannelStatusChanged` events.
3. Confirm a token for tenant A cannot receive tenant B events.

## 17. Logs and Troubleshooting

Use the Aspire Dashboard first. It displays application logs, traces, metrics, resource state, and endpoints.

List Container Apps and follow logs:

```powershell
$ResourceGroup = "rg-tagerai-dev"
az containerapp list --resource-group $ResourceGroup --query "[].{Name:name,Fqdn:properties.configuration.ingress.fqdn}" -o table

az containerapp logs show `
  --resource-group $ResourceGroup `
  --name "<api-container-app-name>" `
  --follow
```

### Common Failures

| Symptom | Cause and resolution |
|---|---|
| Aspire cannot create role assignments | Grant the service connection identity `Role Based Access Control Administrator` on the resource group. |
| Provider is not registered | Register `Microsoft.App`, `Microsoft.DBforPostgreSQL`, `Microsoft.KeyVault`, and the other providers in section 5. |
| AppHost parameter is unresolved | Check the exact variable-group name and ensure the YAML maps it into `env`. |
| JWT configuration fails | `Parameters__jwt_secret` must contain at least 32 bytes. |
| PostgreSQL authentication fails | Check the username/password variables and redeploy. Do not edit the generated connection string manually. |
| Migration fails on duplicate channel ownership | Resolve duplicate active `(type, external_account_id)` channel data before applying the uniqueness migration. |
| Instagram token cannot decrypt | Restore the token encryption key used to encrypt the seeded or stored channel token. |
| OAuth redirect mismatch | The Meta redirect URL and `Parameters__instagram_callback_url` must match exactly. |
| Browser reports CORS failure | `Parameters__frontend_origin` must be the exact browser origin with no trailing slash. |
| Confirmation email is missing | Check Mailpit state and API logs. The API must resolve Mailpit's internal SMTP endpoint. |
| Mailpit returns 401 | Use the credentials stored in `Parameters__mailpit_ui_auth`. |
| SignalR becomes inconsistent | Verify the API still has exactly one replica. Redis is required before scaling out. |

## 18. Connecting to Azure PostgreSQL From a Developer Machine

The generated server permits Azure services but does not automatically permit your workstation IP.

Find the server:

```powershell
$ServerName = az postgres flexible-server list `
  --resource-group rg-tagerai-dev `
  --query "[0].name" `
  --output tsv
```

Add your public IP temporarily:

```powershell
$MyIp = (Invoke-RestMethod "https://api.ipify.org")

az postgres flexible-server firewall-rule create `
  --resource-group rg-tagerai-dev `
  --name $ServerName `
  --rule-name developer-temporary `
  --start-ip-address $MyIp `
  --end-ip-address $MyIp
```

Delete the rule when finished:

```powershell
az postgres flexible-server firewall-rule delete `
  --resource-group rg-tagerai-dev `
  --name $ServerName `
  --rule-name developer-temporary `
  --yes
```

Retrieve the current PostgreSQL username and password from the secured Azure DevOps variable group. Do not put them into tracked settings.

## 19. Updating and Rotating Configuration

For ordinary changes:

1. Update the variable group.
2. Run the pipeline again.
3. Aspire creates a new Container App revision with the updated secret references.

Safe to rotate directly:

- JWT secret, after accepting that existing JWTs become invalid.
- Webhook verify token, after updating Meta at the same time.
- Mailpit UI password.
- PostgreSQL password, only through a coordinated database credential update.

Do not rotate the Instagram token encryption key directly. First decrypt all channel tokens with the old key and re-encrypt them with the new key, or require every channel to reconnect.

## 20. Rollback

For an application rollback:

1. Revert or select the previous known-good commit.
2. Run the pipeline for that commit.
3. Aspire rebuilds and deploys the prior application version.

Database migrations are not automatically reversed. If a deployment included a migration, review its `Down` operation and data impact before attempting a database rollback.

## 21. Delete the Development Environment

Because every resource is in one dedicated resource group, complete cleanup is:

```powershell
az group delete --name rg-tagerai-dev --yes --no-wait
```

Then remove or disable:

- The Azure DevOps service connection.
- The Azure DevOps environment.
- The `TagerAI-Azure-Dev` variable group.
- Meta callback URLs that point to the deleted hostname.

## Appendix A: Deploy the Angular Frontend

The current frontend is Angular 21 and builds to:

```text
dist/TagerAiFrontend/browser
```

Azure Static Web Apps is a better fit than Container Apps for this static frontend. Keep its pipeline separate from the backend pipeline.

### A.1 Correct Production Configuration

The frontend currently imports `src/environments/environment.ts`, but `angular.json` does not replace it for production. Add this to the production build configuration:

```json
"fileReplacements": [
  {
    "replace": "src/environments/environment.ts",
    "with": "src/environments/environment.prod.ts"
  }
]
```

For a durable deployment workflow, prefer a runtime configuration file over committing an Azure API hostname into TypeScript. A typical runtime configuration contains:

```json
{
  "apiUrl": "https://<api-host>/api",
  "realtimeHubUrl": "https://<api-host>/hubs/inbox"
}
```

Load that file before Angular bootstraps and inject it through a configuration service. The frontend pipeline can create the deployed config from non-secret Azure DevOps variables.

### A.2 Add SPA Routing Configuration

Place `staticwebapp.config.json` under `public` so Angular copies it into the build output:

```json
{
  "navigationFallback": {
    "rewrite": "/index.html",
    "exclude": [
      "/assets/*.{css,js,png,jpg,jpeg,gif,svg,ico,woff,woff2}",
      "/*.{css,js,ico,json}"
    ]
  }
}
```

### A.3 Create Azure Static Web Apps

1. Create an Azure Static Web App using the Free plan for development.
2. Choose Azure DevOps as the source or create the resource without automatic deployment.
3. Copy its deployment token.
4. Store the token as secret variable `AZURE_STATIC_WEB_APPS_API_TOKEN` in a frontend variable group.
5. Store the API and SignalR URLs as non-secret frontend variables.

### A.4 Frontend Pipeline Shape

The frontend pipeline should:

```yaml
trigger:
  branches:
    include:
      - dev
      - main

pool:
  vmImage: ubuntu-latest

steps:
  - checkout: self

  - task: NodeTool@0
    inputs:
      versionSpec: 22.x

  - script: npm ci
    displayName: Install dependencies

  - script: npm run build
    displayName: Build Angular

  - task: AzureStaticWebApp@0
    inputs:
      app_location: dist/TagerAiFrontend/browser
      skip_app_build: true
      azure_static_web_apps_api_token: $(AZURE_STATIC_WEB_APPS_API_TOKEN)
```

If runtime config is generated during the pipeline, create it in `dist/TagerAiFrontend/browser` after `npm run build` and before `AzureStaticWebApp@0`.

### A.5 Connect Frontend and Backend

After Azure gives the frontend a URL such as `https://<frontend-host>`:

1. Update `Parameters__frontend_origin` to `https://<frontend-host>`.
2. Update `Parameters__frontend_completion_url` to `https://<frontend-host>/settings/channels`.
3. Run the backend pipeline.
4. Update the Meta OAuth completion flow if its frontend URL is configured separately.
5. Register the frontend URL in any Azure Static Web Apps authentication or custom-domain settings in use.

The backend redeployment updates CORS, email confirmation/reset links, and the Instagram completion redirect. SignalR automatically uses secure WebSockets through the public API HTTPS hostname.
