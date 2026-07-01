using CommunityEventManagement.Business.Caching;
using CommunityEventManagement.Business.Interfaces;
using CommunityEventManagement.Business.Services;
using CommunityEventManagement.Business.Validators;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace CommunityEventManagement.Business;

/// <summary>Extension methods for registering the Business layer with Microsoft DI.</summary>
public static class BusinessServiceExtensions
{
    public static IServiceCollection AddBusinessLayer(this IServiceCollection services)
    {
        // AutoMapper — scans this assembly for all Profile subclasses
        services.AddAutoMapper(typeof(BusinessServiceExtensions).Assembly);

        // FluentValidation
        services.AddValidatorsFromAssemblyContaining<CreateEventValidator>();

        // Caching
        services.AddMemoryCache();
        services.AddSingleton<ICacheService, CacheService>();

        // Business services (Scoped — one per request)
        services.AddScoped<IEventService, EventService>();
        services.AddScoped<IParticipantService, ParticipantService>();
        services.AddScoped<IRegistrationService, RegistrationService>();
        services.AddScoped<IVenueService, VenueService>();
        services.AddScoped<IActivityService, ActivityService>();

        return services;
    }
}
