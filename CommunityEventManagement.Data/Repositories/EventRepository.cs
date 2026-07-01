using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Data.Repositories;

/// <summary>Event-specific repository with complex queries including eager loading and filtering.</summary>
public class EventRepository : GenericRepository<Event>, IEventRepository
{
    public EventRepository(AppDbContext context, ILogger<EventRepository> logger)
        : base(context, logger) { }

    public async Task<IEnumerable<Event>> GetUpcomingEventsAsync()
    {
        return await _dbSet
            .Where(e => e.EventDate >= DateTime.UtcNow && e.Status != EventStatus.Cancelled)
            .Include(e => e.EventVenues).ThenInclude(ev => ev.Venue)
            .Include(e => e.EventActivities).ThenInclude(ea => ea.Activity)
            .Include(e => e.Registrations)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Event>> GetEventsByVenueAsync(Guid venueId)
    {
        return await _dbSet
            .Where(e => e.EventVenues.Any(ev => ev.VenueId == venueId))
            .Include(e => e.EventVenues).ThenInclude(ev => ev.Venue)
            .Include(e => e.Registrations)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Event>> GetEventsByActivityAsync(Guid activityId)
    {
        return await _dbSet
            .Where(e => e.EventActivities.Any(ea => ea.ActivityId == activityId))
            .Include(e => e.EventActivities).ThenInclude(ea => ea.Activity)
            .Include(e => e.Registrations)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Event>> GetEventsByDateRangeAsync(DateTime startDate, DateTime endDate)
    {
        return await _dbSet
            .Where(e => e.EventDate >= startDate && e.EventDate <= endDate)
            .Include(e => e.EventVenues).ThenInclude(ev => ev.Venue)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<Event?> GetEventWithAllDetailsAsync(Guid eventId)
    {
        return await _dbSet
            .Where(e => e.EventId == eventId)
            .Include(e => e.EventVenues).ThenInclude(ev => ev.Venue)
            .Include(e => e.EventActivities).ThenInclude(ea => ea.Activity)
            .Include(e => e.Registrations).ThenInclude(r => r.Participant)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<Event>> SearchEventsAsync(string searchTerm)
    {
        var term = searchTerm.ToLower();
        return await _dbSet
            .Where(e => e.EventName.ToLower().Contains(term) || e.Description.ToLower().Contains(term))
            .Include(e => e.EventVenues).ThenInclude(ev => ev.Venue)
            .OrderBy(e => e.EventDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<Event>> FilterEventsAsync(
        DateTime? startDate, DateTime? endDate, Guid? venueId, ActivityType? activityType, string? searchTerm)
    {
        var query = _dbSet
            .Include(e => e.EventVenues).ThenInclude(ev => ev.Venue)
            .Include(e => e.EventActivities).ThenInclude(ea => ea.Activity)
            .Include(e => e.Registrations)
            .AsQueryable();

        if (startDate.HasValue)
            query = query.Where(e => e.EventDate >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(e => e.EventDate <= endDate.Value);
        if (venueId.HasValue)
            query = query.Where(e => e.EventVenues.Any(ev => ev.VenueId == venueId.Value));
        if (activityType.HasValue)
            query = query.Where(e => e.EventActivities.Any(ea => ea.Activity.ActivityType == activityType.Value));
        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            var term = searchTerm.ToLower();
            query = query.Where(e => e.EventName.ToLower().Contains(term) || e.Description.ToLower().Contains(term));
        }

        return await query.OrderBy(e => e.EventDate).ToListAsync();
    }
}
