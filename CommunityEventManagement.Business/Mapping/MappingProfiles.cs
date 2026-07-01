using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Domain.Models;

namespace CommunityEventManagement.Business.Mapping;

/// <summary>AutoMapper profile for Event entity ↔ DTOs.</summary>
public class EventMappingProfile : Profile
{
    public EventMappingProfile()
    {
        CreateMap<Event, EventListDto>()
            .ForMember(d => d.ParticipantCount, o => o.MapFrom(s =>
                s.Registrations.Count(r => r.Status != Domain.Enums.RegistrationStatus.Cancelled)))
            .ForMember(d => d.VenueNames, o => o.MapFrom(s =>
                string.Join(", ", s.EventVenues.Select(ev => ev.Venue.VenueName))))
            .ForMember(d => d.ActivityNames, o => o.MapFrom(s =>
                string.Join(", ", s.EventActivities.Select(ea => ea.Activity.ActivityName))));

        CreateMap<Event, EventDetailDto>()
            .IncludeBase<Event, EventListDto>()
            .ForMember(d => d.Venues, o => o.MapFrom(s => s.EventVenues.Select(ev => ev.Venue)))
            .ForMember(d => d.Activities, o => o.MapFrom(s => s.EventActivities.Select(ea => ea.Activity)))
            .ForMember(d => d.Registrations, o => o.MapFrom(s => s.Registrations));

        CreateMap<CreateEventDto, Event>()
            .ForMember(d => d.EventId, o => o.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.CreatedDate, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true));

        CreateMap<UpdateEventDto, Event>()
            .ForMember(d => d.ModifiedDate, o => o.MapFrom(_ => DateTime.UtcNow));
    }
}

/// <summary>AutoMapper profile for Participant entity ↔ DTOs.</summary>
public class ParticipantMappingProfile : Profile
{
    public ParticipantMappingProfile()
    {
        CreateMap<Participant, ParticipantDetailDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()))
            .ForMember(d => d.CreatedDate, o => o.MapFrom(s => s.CreatedDate))
            .ForMember(d => d.TotalRegistrations, o => o.MapFrom(s => s.Registrations.Count));

        CreateMap<CreateParticipantDto, Participant>()
            .ForMember(d => d.ParticipantId, o => o.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.PasswordHash, o => o.Ignore())
            .ForMember(d => d.RegistrationDate, o => o.MapFrom(_ => DateTime.UtcNow))
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true));

        CreateMap<UpdateParticipantDto, Participant>()
            .ForMember(d => d.ModifiedDate, o => o.MapFrom(_ => DateTime.UtcNow));
    }
}

/// <summary>AutoMapper profile for Registration entity ↔ DTOs.</summary>
public class RegistrationMappingProfile : Profile
{
    public RegistrationMappingProfile()
    {
        CreateMap<Registration, RegistrationDetailDto>()
            .ForMember(d => d.EventName, o => o.MapFrom(s => s.Event.EventName))
            .ForMember(d => d.EventDate, o => o.MapFrom(s => s.Event.EventDate))
            .ForMember(d => d.ParticipantName, o => o.MapFrom(s => s.Participant.FullName))
            .ForMember(d => d.ParticipantEmail, o => o.MapFrom(s => s.Participant.Email));
    }
}

/// <summary>AutoMapper profile for Venue entity ↔ DTOs.</summary>
public class VenueMappingProfile : Profile
{
    public VenueMappingProfile()
    {
        CreateMap<Venue, VenueDetailDto>()
            .ForMember(d => d.EventCount, o => o.MapFrom(s => s.EventVenues.Count));

        CreateMap<CreateVenueDto, Venue>()
            .ForMember(d => d.VenueId, o => o.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true));
    }
}

/// <summary>AutoMapper profile for Activity entity ↔ DTOs.</summary>
public class ActivityMappingProfile : Profile
{
    public ActivityMappingProfile()
    {
        CreateMap<Activity, ActivityDetailDto>();

        CreateMap<CreateActivityDto, Activity>()
            .ForMember(d => d.ActivityId, o => o.MapFrom(_ => Guid.NewGuid()))
            .ForMember(d => d.IsActive, o => o.MapFrom(_ => true));
    }
}
