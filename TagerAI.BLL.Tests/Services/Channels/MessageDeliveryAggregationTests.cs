using TagerAI.BLL.Services.Channels;
using TagerAI.DAL.Data.Models;
using TagerAI.DAL.Data.Models.Messaging.Enums;

namespace TagerAI.BLL.Tests.Services.Channels;

public sealed class MessageDeliveryAggregationTests
{
    [Theory]
    [InlineData("sent", "sent", "sent")]
    [InlineData("sent", "delivered", "sent")]
    [InlineData("delivered", "read", "delivered")]
    [InlineData("read", "read", "read")]
    [InlineData("sent", "failed", "failed")]
    public void Aggregate_uses_failure_or_the_least_advanced_part(
        string first,
        string second,
        string expected)
    {
        var dispatches = new[]
        {
            new MessageDispatch { Status = first },
            new MessageDispatch { Status = second }
        };

        Assert.Equal(expected, OutboundMessageService.AggregateStatus(dispatches));
    }
}
