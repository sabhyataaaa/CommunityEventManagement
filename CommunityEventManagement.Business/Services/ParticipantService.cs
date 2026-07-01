using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Exceptions;
using CommunityEventManagement.Business.Interfaces;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Business.Services;

/// <summary>Participant service — registration, authentication, and profile management using BCrypt.</summary>
public class ParticipantService : IParticipantService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ParticipantService> _logger;

    public ParticipantService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ParticipantService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ParticipantDetailDto> RegisterParticipantAsync(CreateParticipantDto dto)
    {
        if (await _unitOfWork.Participants.EmailExistsAsync(dto.Email))
            throw new BusinessException($"Email '{dto.Email}' is already registered.");

        var participant = _mapper.Map<Participant>(dto);
        participant.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);

        await _unitOfWork.Participants.AddAsync(participant);
        await _unitOfWork.SaveAsync();

        _logger.LogInformation("Registered participant: {Email}", dto.Email);
        return _mapper.Map<ParticipantDetailDto>(participant);
    }

    public async Task<ParticipantDetailDto> UpdateParticipantAsync(UpdateParticipantDto dto)
    {
        var participant = await _unitOfWork.Participants.GetByIdAsync(dto.ParticipantId)
            ?? throw new NotFoundException("Participant", dto.ParticipantId);

        _mapper.Map(dto, participant);
        _unitOfWork.Participants.Update(participant);
        await _unitOfWork.SaveAsync();
        return _mapper.Map<ParticipantDetailDto>(participant);
    }

    public async Task<ParticipantDetailDto?> GetParticipantAsync(Guid participantId)
    {
        var participant = await _unitOfWork.Participants.GetByIdAsync(participantId);
        return participant == null ? null : _mapper.Map<ParticipantDetailDto>(participant);
    }

    public async Task<ParticipantDetailDto?> GetParticipantByEmailAsync(string email)
    {
        var participant = await _unitOfWork.Participants.GetByEmailAsync(email);
        return participant == null ? null : _mapper.Map<ParticipantDetailDto>(participant);
    }

    public async Task<IEnumerable<ParticipantDetailDto>> GetAllParticipantsAsync()
    {
        var participants = await _unitOfWork.Participants.GetActiveParticipantsAsync();
        return _mapper.Map<IEnumerable<ParticipantDetailDto>>(participants);
    }

    public async Task<ParticipantDetailDto?> AuthenticateAsync(LoginDto dto)
    {
        var participant = await _unitOfWork.Participants.GetByEmailAsync(dto.Email);
        if (participant == null) return null;
        if (!BCrypt.Net.BCrypt.Verify(dto.Password, participant.PasswordHash)) return null;
        return _mapper.Map<ParticipantDetailDto>(participant);
    }

    public async Task DeleteParticipantAsync(Guid participantId)
    {
        await _unitOfWork.Participants.DeleteAsync(participantId);
        await _unitOfWork.SaveAsync();
    }
}
