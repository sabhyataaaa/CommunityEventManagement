using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Models;

namespace CommunityEventManagement.Domain.Interfaces;

/// <summary>Registration-specific repository operations.</summary>
public interface IRegistrationRepository : IRepository<Registration>
{
    Task<IEnumerable<Registration>> GetEventRegistrationsAsync(Guid eventId);
    Task<IEnumerable<Registration>> GetParticipantRegistrationsAsync(Guid participantId);
    Task<IEnumerable<Registration>> GetRegistrationsByStatusAsync(RegistrationStatus status);
    Task<bool> CheckDuplicateRegistrationAsync(Guid eventId, Guid participantId);
    Task<Registration?> GetRegistrationWithDetailsAsync(Guid registrationId);
    Task<int> GetEventRegistrationCountAsync(Guid eventId);
}
