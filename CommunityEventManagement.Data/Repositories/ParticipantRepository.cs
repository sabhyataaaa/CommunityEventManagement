using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Data.Repositories;

/// <summary>Participant-specific repository operations.</summary>
public class ParticipantRepository : GenericRepository<Participant>, IParticipantRepository
{
    public ParticipantRepository(AppDbContext context, ILogger<ParticipantRepository> logger)
        : base(context, logger) { }

    public async Task<Participant?> GetByEmailAsync(string email)
    {
        return await _dbSet.FirstOrDefaultAsync(p => p.Email.ToLower() == email.ToLower());
    }

    public async Task<IEnumerable<Participant>> GetActiveParticipantsAsync()
    {
        return await _dbSet.Where(p => p.IsActive).OrderBy(p => p.LastName).ToListAsync();
    }

    public async Task<int> GetParticipantCountByEventAsync(Guid eventId)
    {
        return await _context.Registrations
            .CountAsync(r => r.EventId == eventId && r.IsActive);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _dbSet.AnyAsync(p => p.Email.ToLower() == email.ToLower());
    }
}
