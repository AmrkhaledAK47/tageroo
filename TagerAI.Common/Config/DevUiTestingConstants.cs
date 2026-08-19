using System;

namespace TagerAI.Common.Config;

/// <summary>
/// Constants used to simulate a live environment in the Dev UI.
/// Generating a new ConversationId per application run ensures that each time the API
/// starts, the Dev UI gets a fresh conversation and context.
/// </summary>
public static class DevUiTestingConstants
{
    public static readonly Guid TenantId = Guid.Parse("8fbc1a2a-9e19-4fae-62e9-189bb3c28326");

    // Generates a fresh conversation ID for this runtime session
    public static readonly Guid ConversationId = Guid.NewGuid();

    // Generates a fresh customer ID for this runtime session
    public static readonly Guid CustomerId = Guid.NewGuid();


    // Fixed channel ID so the Dev UI channel remains the same across restarts
    public static readonly Guid ChannelId = Guid.Parse("11111111-2222-3333-4444-555555555555");

}
