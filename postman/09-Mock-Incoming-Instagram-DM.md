# 09 - Mock Incoming Instagram DM

This request simulates an Instagram customer sending a direct message to a connected merchant account. It is intended for local Inbox development when a real Meta test account is unavailable.

## What It Tests

- Resolving the tenant from the connected Instagram channel.
- Finding or creating the customer.
- Finding or creating the conversation.
- Persisting the inbound message.
- Updating the conversation preview and unread count.
- Publishing the Inbox SignalR event.

It does **not** test Meta HMAC validation or the durable webhook queue. Use request `10 - Real signed inbound webhook` for those behaviors.

## Prerequisites

1. Run the API with `ASPNETCORE_ENVIRONMENT=Development`.
2. Complete the Instagram OAuth connection flow.
3. Run `07 - List connected channels` in Postman.
4. Confirm that `externalAccountId` was captured in the active Postman environment.

The mock endpoint returns `404` outside Development.

## Request

```http
POST {{apiBaseUrl}}/mock/webhook/instagram
Content-Type: application/json
```

Authentication is not required by the current mock controller. Never expose this endpoint in production.

## Body

```json
{
  "externalAccountId": "{{externalAccountId}}",
  "senderExternalId": "postman-customer-001",
  "channelMessageId": "{{mockChannelMessageId}}",
  "senderUsername": "postman_customer",
  "content": "Hello from the Postman mock webhook",
  "threadId": "postman-thread-001"
}
```

### Fields

| Field | Required | Purpose |
|---|---:|---|
| `externalAccountId` | Yes | Instagram professional account ID stored on the connected channel. |
| `senderExternalId` | Yes | Simulated Instagram-scoped customer ID. |
| `channelMessageId` | No | Provider message ID used for idempotency. The Postman script generates it once. |
| `senderUsername` | No | Display handle for the simulated customer. |
| `content` | Yes | Incoming text message. |
| `threadId` | No | Simulated provider conversation/thread ID. |

## Expected Response

For a newly processed message:

```json
{
  "processed": true,
  "messageId": "mock_00000000-0000-0000-0000-000000000000"
}
```

If no channel matches `externalAccountId`, the endpoint returns `404`:

```text
No channel found for ExternalAccountId {externalAccountId}
```

## Verify The Inbox

After sending the mock request, run these collection requests in order:

1. `11 - List conversations`
2. `12 - Total unread count`
3. `13 - Conversation details`
4. `14 - Conversation message history`
5. `16 - Mark conversation read`
6. `12 - Total unread count` again

The conversation should appear at the top, its unread count should initially increase, and marking it read should reset the count.

## Idempotency Check

Send request `09` twice without changing `mockChannelMessageId`. The same provider message ID must not create a second message.

To simulate a new incoming message, clear `mockChannelMessageId` in the Postman environment and send the request again. The pre-request script will generate a new value.

## Successful Outbound Replies

The mock customer ID is not a real Instagram user, so an outbound reply to this conversation is expected to fail at Meta. Use this failure to test request `18 - Retry failed outbound message`.

For a successful outbound reply, first send a real DM from a Meta test user, select the resulting real conversation, and then run request `17 - Send outbound reply`.
