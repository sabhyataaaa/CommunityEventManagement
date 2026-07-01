using CommunityEventManagement.Domain.Models;

namespace CommunityEventManagement.Domain.Interfaces;

/// <summary>Participant-specific repository operations.</summary>
public interface IParticipantRepository : IRepository<Participant>
{
    Task<Participant?> GetByEmailAsync(string email);
    Task<IEnumerable<Participant>> GetActiveParticipantsAsync();
    Task<int> GetParticipantCountByEventAsync(Guid eventId);
    Task<bool> EmailExistsAsync(string email);
}
