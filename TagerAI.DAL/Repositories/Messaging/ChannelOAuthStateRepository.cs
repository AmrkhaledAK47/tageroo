using Microsoft.EntityFrameworkCore;
using TagerAI.DAL.Data.Context;
using TagerAI.DAL.Data.Models;

namespace TagerAI.DAL.Repositories.Messaging;

public class ChannelOAuthStateRepository : IChannelOAuthStateRepository
{
    private readonly AppDbContext _context;

    public ChannelOAuthStateRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task CreateAsync(ChannelOAuthState state, CancellationToken cancellationToken = default)
    {
        _context.ChannelOAuthStates.Add(state);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<ChannelOAuthState?> ConsumeAsync(
        string stateHash,
        string provider,
        DateTimeOffset now,
        CancellationToken cancellationToken = default)
    {
        var state = await _context.ChannelOAuthStates
            .FirstOrDefaultAsync(candidate =>
                candidate.StateHash == stateHash &&
                candidate.Provider == provider &&
                candidate.ConsumedAt == null &&
                candidate.ExpiresAt > now, cancellationToken);

        if (state is null)
        {
            return null;
        }

        state.ConsumedAt = now;
        await _context.SaveChangesAsync(cancellationToken);
        return state;
    }
}
