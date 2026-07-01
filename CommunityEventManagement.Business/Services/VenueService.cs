using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Exceptions;
using CommunityEventManagement.Business.Interfaces;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Business.Services;

/// <summary>Venue management service.</summary>
public class VenueService : IVenueService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<VenueService> _logger;

    public VenueService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<VenueService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<VenueDetailDto> CreateVenueAsync(CreateVenueDto dto)
    {
        var venue = _mapper.Map<Venue>(dto);
        await _unitOfWork.Venues.AddAsync(venue);
        await _unitOfWork.SaveAsync();
        _logger.LogInformation("Created venue: {Name}", dto.VenueName);
        return _mapper.Map<VenueDetailDto>(venue);
    }

    public async Task<VenueDetailDto> UpdateVenueAsync(Guid venueId, CreateVenueDto dto)
    {
        var venue = await _unitOfWork.Venues.GetByIdAsync(venueId)
            ?? throw new NotFoundException("Venue", venueId);
        _mapper.Map(dto, venue);
        _unitOfWork.Venues.Update(venue);
        await _unitOfWork.SaveAsync();
        return _mapper.Map<VenueDetailDto>(venue);
    }

    public async Task DeleteVenueAsync(Guid venueId)
    {
        await _unitOfWork.Venues.DeleteAsync(venueId);
        await _unitOfWork.SaveAsync();
    }

    public async Task<VenueDetailDto?> GetVenueAsync(Guid venueId)
    {
        var venue = await _unitOfWork.Venues.GetByIdAsync(venueId);
        return venue == null ? null : _mapper.Map<VenueDetailDto>(venue);
    }

    public async Task<IEnumerable<VenueDetailDto>> GetAllVenuesAsync()
    {
        var venues = await _unitOfWork.Venues.GetPagedAsync(1, 200);
        return _mapper.Map<IEnumerable<VenueDetailDto>>(venues);
    }

    public async Task<IEnumerable<VenueDetailDto>> GetAvailableVenuesAsync(int requiredCapacity)
    {
        var venues = await _unitOfWork.Venues.GetAvailableVenuesAsync(requiredCapacity);
        return _mapper.Map<IEnumerable<VenueDetailDto>>(venues);
    }
}
