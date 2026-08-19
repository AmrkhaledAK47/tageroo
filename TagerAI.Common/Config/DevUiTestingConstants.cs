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
    
    // Fixed conversation ID so the Dev UI session history remains the same across restarts
    public static readonly Guid ConversationId = Guid.Parse("99999999-8888-7777-6666-555555555555");
    
    // Fixed customer ID so the Dev UI customer remains the same across restarts
    public static readonly Guid CustomerId = Guid.Parse("44444444-3333-2222-1111-000000000000");

    // Fixed channel ID so the Dev UI channel remains the same across restarts
    public static readonly Guid ChannelId = Guid.Parse("11111111-2222-3333-4444-555555555555");
}
