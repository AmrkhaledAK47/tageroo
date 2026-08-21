# AI-SYS-03 and AI-SYS-06 Implementation

## Goal

Provide one-command local orchestration for the API, pgvector-enabled PostgreSQL,
Redis, Mailpit, the Aspire dashboard, and Microsoft Agent Framework DevUI.
This is local developer tooling only and does not change the production topology.

## Architecture

```text
TagerAI.API.AppHost
  |-- PostgreSQL (pgvector/pgvector:pg17)
  |-- Redis (AI session cache)
  |-- Mailpit
  `-- TagerAI.API
        |-- normal REST, SignalR, and worker endpoints
        |-- TagerAI.AI agents registered through keyed DI
        |-- /devui (local run mode only)
        `-- /internal/dev/ai/smoke (local, authenticated, optional)
```

There is deliberately no separate DevHost service. Agent composition remains in
`TagerAI.AI`; HTTP hosting and DevUI remain in `TagerAI.API`; AppHost only
orchestrates local resources.

## Delivery Stages

1. Use `pgvector/pgvector:pg17` for the local PostgreSQL resource.
2. Reference the named `DefaultConnection` database from the API.
3. Add an Aspire Redis resource named `session-cache`.
4. Bind Redis to `IDistributedCache` through service discovery.
5. Fall back to in-memory distributed cache only when the API is run without Aspire.
6. Store tenant/conversation AI session snapshots with a bounded TTL and isolated keys.
7. Register `OrchestratorAgent`, `OrderAgent`, and `CustomerReplyAgent` as keyed
   Microsoft Agent Framework agents.
8. Use published Agent Framework NuGet packages; do not vendor or pin framework source.
9. Host DevUI and its OpenAI-compatible development endpoints in `TagerAI.API`.
10. Enable DevUI only when the environment is Development and
    `DevTools:Enabled=true`.
11. Have AppHost set the dev-tools switch only in local run mode.
12. Embed allow-listed, sanitized replay transcripts in the API assembly.
13. Keep prompt, tool, and provider telemetry content capture disabled.
14. Emit service and agent spans to the Aspire dashboard through OTLP.
15. Validate cache isolation, prompt loading, agent registration, solution build,
    tests, AppHost startup, DevUI loading, replay tools, and an API-to-provider trace.

## Package Ownership

- `TagerAI.AI` references `Microsoft.Agents.AI` because it constructs agents.
- `TagerAI.API` references `Microsoft.Agents.AI.DevUI`,
  `Microsoft.Agents.AI.Hosting`, and `Microsoft.Agents.AI.Hosting.OpenAI` because it
  hosts the local UI and protocol endpoints.
- Existing Azure OpenAI and Microsoft.Extensions.AI packages remain in
  `TagerAI.AI`, where the provider adapter is implemented.

## Security Boundary

DevUI is not enabled merely because an environment is named Development. Both
conditions are required:

```text
IHostEnvironment.IsDevelopment() == true
DevTools:Enabled == true
```

The committed default is false. AppHost injects true only in local run mode.
Publish mode never enables it. Replay fixtures contain synthetic data and are
allow-listed by name. OpenTelemetry does not capture prompt or response content.

## Validation Checklist

- [x] AppHost references API, pgvector PostgreSQL, Redis, and Mailpit.
- [x] Connection strings flow through Aspire service discovery.
- [x] Redis backs `IDistributedCache` for AI sessions.
- [x] API hosts the three named Agent Framework agents.
- [x] DevUI code is excluded unless the two-part local gate is satisfied.
- [x] Replay transcripts are embedded and do not call Instagram webhooks.
- [x] Solution Release build succeeds.
- [x] AppHost launches all local resources on a machine with Docker running.
- [x] DevUI loads at the API `/devui` endpoint.
- [x] Replay invocation shows agent/tool latency in DevUI.
- [x] Aspire shows an API-to-provider end-to-end trace.

Validated locally on 2026-07-24 with Docker, Redis, pgvector PostgreSQL, and the
configured Microsoft Foundry deployment.
