using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Exceptions;
using CommunityEventManagement.Business.Interfaces;
using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Business.Services;

/// <summary>
/// Registration service — manages the event registration workflow including
/// duplicate checks, capacity enforcement, and check-in management.
/// </summary>
public class RegistrationService : IRegistrationService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<RegistrationService> _logger;

    public RegistrationService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<RegistrationService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<RegistrationDetailDto> RegisterForEventAsync(RegisterForEventDto dto)
    {
        var ev = await _unitOfWork.Events.GetEventWithAllDetailsAsync(dto.EventId)
            ?? throw new NotFoundException("Event", dto.EventId);

        if (ev.EventDate < DateTime.UtcNow)
            throw new EventExpiredException();

        if (ev.Status == EventStatus.Cancelled)
            throw new BusinessException("Cannot register for a cancelled event.");

        _ = await _unitOfWork.Participants.GetByIdAsync(dto.ParticipantId)
            ?? throw new NotFoundException("Participant", dto.ParticipantId);

        // Capacity check against minimum venue capacity
        var currentCount = await _unitOfWork.Registrations.GetEventRegistrationCountAsync(dto.EventId);
        if (ev.EventVenues.Count > 0)
        {
            var venueCapacity = ev.EventVenues.Min(ev => ev.Venue?.Capacity ?? int.MaxValue);
            if (currentCount >= venueCapacity)
                throw new EventFullException();
        }

        if (await _unitOfWork.Registrations.CheckDuplicateRegistrationAsync(dto.EventId, dto.ParticipantId))
            throw new DuplicateRegistrationException();

        var registration = new Registration
        {
            EventId = dto.EventId,
            ParticipantId = dto.ParticipantId,
            Status = RegistrationStatus.Registered
        };

        await _unitOfWork.Registrations.AddAsync(registration);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Participant {P} registered for event {E}", dto.ParticipantId, dto.EventId);

        var detail = await _unitOfWork.Registrations.GetRegistrationWithDetailsAsync(registration.RegistrationId);
        return _mapper.Map<RegistrationDetailDto>(detail!);
    }

    public async Task CancelRegistrationAsync(Guid registrationId)
    {
        var reg = await _unitOfWork.Registrations.GetByIdAsync(registrationId)
            ?? throw new NotFoundException("Registration", registrationId);

        reg.Status = RegistrationStatus.Cancelled;
        reg.ModifiedDate = DateTime.UtcNow;
        _unitOfWork.Registrations.Update(reg);
        await _unitOfWork.SaveAsync();
        _logger.LogInformation("Cancelled registration {Id}", registrationId);
    }

    public async Task<RegistrationDetailDto?> GetRegistrationAsync(Guid registrationId)
    {
        var reg = await _unitOfWork.Registrations.GetRegistrationWithDetailsAsync(registrationId);
        return reg == null ? null : _mapper.Map<RegistrationDetailDto>(reg);
    }

    public async Task<IEnumerable<RegistrationDetailDto>> GetEventRegistrationsAsync(Guid eventId)
    {
        var regs = await _unitOfWork.Registrations.GetEventRegistrationsAsync(eventId);
        return _mapper.Map<IEnumerable<RegistrationDetailDto>>(regs);
    }

    public async Task<IEnumerable<RegistrationDetailDto>> GetParticipantRegistrationsAsync(Guid participantId)
    {
        var regs = await _unitOfWork.Registrations.GetParticipantRegistrationsAsync(participantId);
        return _mapper.Map<IEnumerable<RegistrationDetailDto>>(regs);
    }

    public async Task CheckInParticipantAsync(Guid registrationId)
    {
        var reg = await _unitOfWork.Registrations.GetByIdAsync(registrationId)
            ?? throw new NotFoundException("Registration", registrationId);

        if (reg.Status == RegistrationStatus.Cancelled)
            throw new BusinessException("Cannot check in a cancelled registration.");

        reg.Status = RegistrationStatus.CheckedIn;
        reg.ModifiedDate = DateTime.UtcNow;
        _unitOfWork.Registrations.Update(reg);
        await _unitOfWork.SaveAsync();
    }

    public async Task<RegistrationStatsDto> GetEventStatsAsync(Guid eventId)
    {
        var ev = await _unitOfWork.Events.GetByIdAsync(eventId)
            ?? throw new NotFoundException("Event", eventId);
        var regs = (await _unitOfWork.Registrations.GetEventRegistrationsAsync(eventId)).ToList();

        return new RegistrationStatsDto
        {
            EventId = eventId,
            EventName = ev.EventName,
            TotalRegistrations = regs.Count,
            CheckedIn = regs.Count(r => r.Status == RegistrationStatus.CheckedIn),
            Cancelled = regs.Count(r => r.Status == RegistrationStatus.Cancelled)
        };
    }
}
