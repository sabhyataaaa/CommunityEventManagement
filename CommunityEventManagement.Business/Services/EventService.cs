using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Exceptions;
using CommunityEventManagement.Business.Interfaces;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Business.Services;

/// <summary>
/// Event business service — orchestrates event CRUD, filtering, and venue/activity assignments.
/// Applies SRP: only event-related operations; uses DIP via IUnitOfWork and IMapper abstractions.
/// </summary>
public class EventService : IEventService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<EventService> _logger;

    public EventService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<EventService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<EventDetailDto> CreateEventAsync(CreateEventDto dto)
    {
        _logger.LogInformation("Creating event: {Name}", dto.EventName);
        var ev = _mapper.Map<Event>(dto);

        // Npgsql 6+ requires DateTimeKind.Utc for 'timestamp with time zone' columns.
        // InputDate in Blazor returns DateTimeKind.Unspecified which causes DbUpdateException.
        ev.EventDate = DateTime.SpecifyKind(ev.EventDate, DateTimeKind.Utc);

        await _unitOfWork.Events.AddAsync(ev);

        foreach (var venueId in dto.VenueIds)
        {
            _ = await _unitOfWork.Venues.GetByIdAsync(venueId)
                ?? throw new NotFoundException("Venue", venueId);
            ev.EventVenues.Add(new EventVenue { EventId = ev.EventId, VenueId = venueId });
        }

        foreach (var activityId in dto.ActivityIds)
        {
            _ = await _unitOfWork.Activities.GetByIdAsync(activityId)
                ?? throw new NotFoundException("Activity", activityId);
            ev.EventActivities.Add(new EventActivity { EventId = ev.EventId, ActivityId = activityId });
        }

        await _unitOfWork.SaveAsync();
        var saved = await _unitOfWork.Events.GetEventWithAllDetailsAsync(ev.EventId)
            ?? throw new NotFoundException("Event", ev.EventId);
        return _mapper.Map<EventDetailDto>(saved);
    }

    public async Task<EventDetailDto> UpdateEventAsync(UpdateEventDto dto)
    {
        // Load with full details so we can diff and update venue/activity links
        var ev = await _unitOfWork.Events.GetEventWithAllDetailsAsync(dto.EventId)
            ?? throw new NotFoundException("Event", dto.EventId);

        // Update scalar fields
        ev.EventName   = dto.EventName;
        ev.Description = dto.Description;
        ev.StartTime   = dto.StartTime;
        ev.EndTime     = dto.EndTime;
        ev.Status      = dto.Status;

        // Ensure UTC (Blazor InputDate returns DateTimeKind.Unspecified)
        ev.EventDate = DateTime.SpecifyKind(dto.EventDate, DateTimeKind.Utc);

        // Re-sync venue — clear existing, add the single new one (if any)
        ev.EventVenues.Clear();
        foreach (var venueId in dto.VenueIds)
        {
            _ = await _unitOfWork.Venues.GetByIdAsync(venueId)
                ?? throw new NotFoundException("Venue", venueId);
            ev.EventVenues.Add(new EventVenue { EventId = ev.EventId, VenueId = venueId });
        }

        // Re-sync activities
        ev.EventActivities.Clear();
        foreach (var activityId in dto.ActivityIds)
        {
            _ = await _unitOfWork.Activities.GetByIdAsync(activityId)
                ?? throw new NotFoundException("Activity", activityId);
            ev.EventActivities.Add(new EventActivity { EventId = ev.EventId, ActivityId = activityId });
        }

        _unitOfWork.Events.Update(ev);
        await _unitOfWork.SaveAsync();
        var updated = await _unitOfWork.Events.GetEventWithAllDetailsAsync(ev.EventId);
        return _mapper.Map<EventDetailDto>(updated!);
    }


    public async Task DeleteEventAsync(Guid eventId)
    {
        await _unitOfWork.Events.DeleteAsync(eventId);
        await _unitOfWork.SaveAsync();
        _logger.LogInformation("Deleted event {Id}", eventId);
    }

    public async Task<EventDetailDto?> GetEventAsync(Guid eventId)
    {
        var ev = await _unitOfWork.Events.GetEventWithAllDetailsAsync(eventId);
        return ev == null ? null : _mapper.Map<EventDetailDto>(ev);
    }

    public async Task<IEnumerable<EventListDto>> GetAllEventsAsync()
    {
        var events = await _unitOfWork.Events.GetUpcomingEventsAsync();
        return _mapper.Map<IEnumerable<EventListDto>>(events);
    }

    public async Task<IEnumerable<EventListDto>> GetUpcomingEventsAsync()
    {
        var events = await _unitOfWork.Events.GetUpcomingEventsAsync();
        return _mapper.Map<IEnumerable<EventListDto>>(events);
    }

    public async Task<IEnumerable<EventListDto>> SearchEventsAsync(string searchTerm)
    {
        var events = await _unitOfWork.Events.SearchEventsAsync(searchTerm);
        return _mapper.Map<IEnumerable<EventListDto>>(events);
    }

    public async Task<IEnumerable<EventListDto>> FilterEventsAsync(EventFilterDto filter)
    {
        var events = await _unitOfWork.Events.FilterEventsAsync(
            filter.StartDate, filter.EndDate, filter.VenueId, filter.ActivityType, filter.SearchTerm);
        return _mapper.Map<IEnumerable<EventListDto>>(events);
    }

    public async Task AddVenueToEventAsync(Guid eventId, Guid venueId)
    {
        var ev = await _unitOfWork.Events.GetByIdAsync(eventId) ?? throw new NotFoundException("Event", eventId);
        _ = await _unitOfWork.Venues.GetByIdAsync(venueId) ?? throw new NotFoundException("Venue", venueId);
        ev.EventVenues.Add(new EventVenue { EventId = eventId, VenueId = venueId });
        _unitOfWork.Events.Update(ev);
        await _unitOfWork.SaveAsync();
    }

    public async Task AddActivityToEventAsync(Guid eventId, Guid activityId)
    {
        var ev = await _unitOfWork.Events.GetByIdAsync(eventId) ?? throw new NotFoundException("Event", eventId);
        _ = await _unitOfWork.Activities.GetByIdAsync(activityId) ?? throw new NotFoundException("Activity", activityId);
        ev.EventActivities.Add(new EventActivity { EventId = eventId, ActivityId = activityId });
        _unitOfWork.Events.Update(ev);
        await _unitOfWork.SaveAsync();
    }

    public async Task RemoveVenueFromEventAsync(Guid eventId, Guid venueId)
    {
        var ev = await _unitOfWork.Events.GetEventWithAllDetailsAsync(eventId) ?? throw new NotFoundException("Event", eventId);
        var link = ev.EventVenues.FirstOrDefault(v => v.VenueId == venueId);
        if (link != null) ev.EventVenues.Remove(link);
        _unitOfWork.Events.Update(ev);
        await _unitOfWork.SaveAsync();
    }

    public async Task RemoveActivityFromEventAsync(Guid eventId, Guid activityId)
    {
        var ev = await _unitOfWork.Events.GetEventWithAllDetailsAsync(eventId) ?? throw new NotFoundException("Event", eventId);
        var link = ev.EventActivities.FirstOrDefault(a => a.ActivityId == activityId);
        if (link != null) ev.EventActivities.Remove(link);
        _unitOfWork.Events.Update(ev);
        await _unitOfWork.SaveAsync();
    }
}
