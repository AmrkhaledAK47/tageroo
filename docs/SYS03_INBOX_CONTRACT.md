# SYS-03 Inbox Backend Contract

SYS-03 runs with the in-memory SignalR lifetime manager. Production must remain a single API instance until `SYS03-TECH-01` adds a Redis backplane.

## REST API

All authenticated routes require a JWT containing `tenant_id` and return `GeneralResult<T>`.

| Method | Route | Purpose |
|---|---|---|
| GET | `/api/channels` | Every tenant channel with display identity, status, and token expiry |
| POST | `/api/channels/instagram/connect` | Create one-time OAuth state and return the Instagram authorization URL |
| GET | `/api/channels/instagram/callback` | Public Instagram OAuth callback |
| GET | `/api/conversations?channelId={optional}&pageNumber=1&pageSize=25` | Recent tenant conversations across all or one tenant-owned channel |
| GET | `/api/conversations/unread-count?channelId={optional}` | Tenant-wide and selected-channel unread counts |
| GET | `/api/conversations/{id}` | Conversation and customer header |
| GET | `/api/conversations/{id}/messages?before={cursor}&pageSize=50` | Cursor-paginated message history |
| PUT | `/api/conversations/{id}/read` | Reset conversation unread count |
| POST | `/api/conversations/{id}/messages` | Send an idempotent text message using `clientMessageId` |
| POST | `/api/messages/{id}/retry` | Retry a failed outbound message |

The frontend must not call Meta's `/{ig-user-id}/subscribed_apps` endpoint. After OAuth succeeds, the API automatically subscribes the connected account to the webhook fields configured in `Instagram:SubscribedWebhookFields` before it stores the encrypted token and reports the channel as connected.

Message pages are returned oldest-to-newest. `nextCursor` loads the previous page and must be treated as opaque by clients. Page sizes are bounded to 100.

## SignalR

The hub is `/hubs/inbox`. JavaScript clients provide the JWT through `accessTokenFactory`; the server accepts the resulting `access_token` query value only for this hub.

The server derives the group from the authenticated `tenant_id`; clients cannot choose a tenant group.

| Event | Payload |
|---|---|
| `ReceiveMessage` | Message, channel-enriched conversation summary, tenant unread total, channel unread total |
| `MessageStatusChanged` | Message ID, conversation ID, channel ID, delivery status, change timestamp |
| `ConversationRead` | Conversation ID, channel ID, tenant unread total, channel unread total |
| `ChannelStatusChanged` | Channel ID and connection status |

## Deferred Work

- `SYS03-TECH-01`: Redis backplane before multi-instance deployment.
- Expanded end-to-end SignalR transport tests remain desirable; PostgreSQL multi-account REST/repository integration coverage is included in `TagerAI.API.IntegrationTests`.
- `SYS03-SEC-01`: Rotate the Meta credential that previously existed in tracked configuration.
- `SYS03-META-01`: Production smoke test after Meta review and permission approval.
