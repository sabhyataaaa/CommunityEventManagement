using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Models;

namespace CommunityEventManagement.Domain.Interfaces;

/// <summary>Event-specific repository operations beyond generic CRUD.</summary>
public interface IEventRepository : IRepository<Event>
{
    Task<IEnumerable<Event>> GetUpcomingEventsAsync();
    Task<IEnumerable<Event>> GetEventsByVenueAsync(Guid venueId);
    Task<IEnumerable<Event>> GetEventsByActivityAsync(Guid activityId);
    Task<IEnumerable<Event>> GetEventsByDateRangeAsync(DateTime startDate, DateTime endDate);
    Task<Event?> GetEventWithAllDetailsAsync(Guid eventId);
    Task<IEnumerable<Event>> SearchEventsAsync(string searchTerm);
    Task<IEnumerable<Event>> FilterEventsAsync(DateTime? startDate, DateTime? endDate, Guid? venueId, ActivityType? activityType, string? searchTerm);
}
