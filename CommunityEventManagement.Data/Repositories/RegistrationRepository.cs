using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Data.Repositories;

/// <summary>Registration-specific repository operations with status management and duplicate checks.</summary>
public class RegistrationRepository : GenericRepository<Registration>, IRegistrationRepository
{
    public RegistrationRepository(AppDbContext context, ILogger<RegistrationRepository> logger)
        : base(context, logger) { }

    public async Task<IEnumerable<Registration>> GetEventRegistrationsAsync(Guid eventId)
    {
        return await _dbSet
            .Where(r => r.EventId == eventId)
            .Include(r => r.Participant)
            .OrderBy(r => r.RegistrationDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Registration>> GetParticipantRegistrationsAsync(Guid participantId)
    {
        return await _dbSet
            .Where(r => r.ParticipantId == participantId)
            .Include(r => r.Event)
            .ThenInclude(e => e.EventVenues).ThenInclude(ev => ev.Venue)
            .OrderByDescending(r => r.RegistrationDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Registration>> GetRegistrationsByStatusAsync(RegistrationStatus status)
    {
        return await _dbSet
            .Where(r => r.Status == status)
            .Include(r => r.Event)
            .Include(r => r.Participant)
            .ToListAsync();
    }

    public async Task<bool> CheckDuplicateRegistrationAsync(Guid eventId, Guid participantId)
    {
        return await _dbSet.AnyAsync(r => r.EventId == eventId && r.ParticipantId == participantId);
    }

    public async Task<Registration?> GetRegistrationWithDetailsAsync(Guid registrationId)
    {
        return await _dbSet
            .Where(r => r.RegistrationId == registrationId)
            .Include(r => r.Event)
            .Include(r => r.Participant)
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetEventRegistrationCountAsync(Guid eventId)
    {
        return await _dbSet.CountAsync(r => r.EventId == eventId && r.Status != RegistrationStatus.Cancelled);
    }
}
