using CommunityEventManagement.Business.DTOs;

namespace CommunityEventManagement.Business.Interfaces;

/// <summary>Event service contract — all event management operations.</summary>
public interface IEventService
{
    Task<EventDetailDto> CreateEventAsync(CreateEventDto dto);
    Task<EventDetailDto> UpdateEventAsync(UpdateEventDto dto);
    Task DeleteEventAsync(Guid eventId);
    Task<EventDetailDto?> GetEventAsync(Guid eventId);
    Task<IEnumerable<EventListDto>> GetAllEventsAsync();
    Task<IEnumerable<EventListDto>> GetUpcomingEventsAsync();
    Task<IEnumerable<EventListDto>> SearchEventsAsync(string searchTerm);
    Task<IEnumerable<EventListDto>> FilterEventsAsync(EventFilterDto filter);
    Task AddVenueToEventAsync(Guid eventId, Guid venueId);
    Task AddActivityToEventAsync(Guid eventId, Guid activityId);
    Task RemoveVenueFromEventAsync(Guid eventId, Guid venueId);
    Task RemoveActivityFromEventAsync(Guid eventId, Guid activityId);
}

/// <summary>Participant service contract — participant management and authentication.</summary>
public interface IParticipantService
{
    Task<ParticipantDetailDto> RegisterParticipantAsync(CreateParticipantDto dto);
    Task<ParticipantDetailDto> UpdateParticipantAsync(UpdateParticipantDto dto);
    Task<ParticipantDetailDto?> GetParticipantAsync(Guid participantId);
    Task<ParticipantDetailDto?> GetParticipantByEmailAsync(string email);
    Task<IEnumerable<ParticipantDetailDto>> GetAllParticipantsAsync();
    Task<ParticipantDetailDto?> AuthenticateAsync(LoginDto dto);
    Task DeleteParticipantAsync(Guid participantId);
}

/// <summary>Registration service contract — event registration workflow.</summary>
public interface IRegistrationService
{
    Task<RegistrationDetailDto> RegisterForEventAsync(RegisterForEventDto dto);
    Task CancelRegistrationAsync(Guid registrationId);
    Task<RegistrationDetailDto?> GetRegistrationAsync(Guid registrationId);
    Task<IEnumerable<RegistrationDetailDto>> GetEventRegistrationsAsync(Guid eventId);
    Task<IEnumerable<RegistrationDetailDto>> GetParticipantRegistrationsAsync(Guid participantId);
    Task CheckInParticipantAsync(Guid registrationId);
    Task<RegistrationStatsDto> GetEventStatsAsync(Guid eventId);
}

/// <summary>Venue service contract.</summary>
public interface IVenueService
{
    Task<VenueDetailDto> CreateVenueAsync(CreateVenueDto dto);
    Task<VenueDetailDto> UpdateVenueAsync(Guid venueId, CreateVenueDto dto);
    Task DeleteVenueAsync(Guid venueId);
    Task<VenueDetailDto?> GetVenueAsync(Guid venueId);
    Task<IEnumerable<VenueDetailDto>> GetAllVenuesAsync();
    Task<IEnumerable<VenueDetailDto>> GetAvailableVenuesAsync(int requiredCapacity);
}

/// <summary>Activity service contract.</summary>
public interface IActivityService
{
    Task<ActivityDetailDto> CreateActivityAsync(CreateActivityDto dto);
    Task<ActivityDetailDto> UpdateActivityAsync(Guid activityId, CreateActivityDto dto);
    Task DeleteActivityAsync(Guid activityId);
    Task<ActivityDetailDto?> GetActivityAsync(Guid activityId);
    Task<IEnumerable<ActivityDetailDto>> GetAllActivitiesAsync();
    Task<IEnumerable<ActivityDetailDto>> GetActivitiesByTypeAsync(Domain.Enums.ActivityType type);
}
