using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Exceptions;
using CommunityEventManagement.Business.Interfaces;
using CommunityEventManagement.Domain.Enums;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.Extensions.Logging;

namespace CommunityEventManagement.Business.Services;

/// <summary>Activity management service.</summary>
public class ActivityService : IActivityService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ILogger<ActivityService> _logger;

    public ActivityService(IUnitOfWork unitOfWork, IMapper mapper, ILogger<ActivityService> logger)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ActivityDetailDto> CreateActivityAsync(CreateActivityDto dto)
    {
        var activity = _mapper.Map<Activity>(dto);
        await _unitOfWork.Activities.AddAsync(activity);
        await _unitOfWork.SaveAsync();
        _logger.LogInformation("Created activity: {Name}", dto.ActivityName);
        return _mapper.Map<ActivityDetailDto>(activity);
    }

    public async Task<ActivityDetailDto> UpdateActivityAsync(Guid activityId, CreateActivityDto dto)
    {
        var activity = await _unitOfWork.Activities.GetByIdAsync(activityId)
            ?? throw new NotFoundException("Activity", activityId);
        _mapper.Map(dto, activity);
        _unitOfWork.Activities.Update(activity);
        await _unitOfWork.SaveAsync();
        return _mapper.Map<ActivityDetailDto>(activity);
    }

    public async Task DeleteActivityAsync(Guid activityId)
    {
        await _unitOfWork.Activities.DeleteAsync(activityId);
        await _unitOfWork.SaveAsync();
    }

    public async Task<ActivityDetailDto?> GetActivityAsync(Guid activityId)
    {
        var activity = await _unitOfWork.Activities.GetByIdAsync(activityId);
        return activity == null ? null : _mapper.Map<ActivityDetailDto>(activity);
    }

    public async Task<IEnumerable<ActivityDetailDto>> GetAllActivitiesAsync()
    {
        var activities = await _unitOfWork.Activities.GetPagedAsync(1, 200);
        return _mapper.Map<IEnumerable<ActivityDetailDto>>(activities);
    }

    public async Task<IEnumerable<ActivityDetailDto>> GetActivitiesByTypeAsync(ActivityType type)
    {
        var activities = await _unitOfWork.Activities.GetActivitiesByTypeAsync(type);
        return _mapper.Map<IEnumerable<ActivityDetailDto>>(activities);
    }
}
