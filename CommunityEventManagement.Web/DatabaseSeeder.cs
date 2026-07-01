using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Interfaces;
using CommunityEventManagement.Data;
using CommunityEventManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace CommunityEventManagement.Web;

/// <summary>Seeds initial admin account and rich sample data when the database is empty.</summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var participantService = services.GetRequiredService<IParticipantService>();
        var eventService       = services.GetRequiredService<IEventService>();
        var venueService       = services.GetRequiredService<IVenueService>();
        var activityService    = services.GetRequiredService<IActivityService>();
        var db                 = services.GetRequiredService<AppDbContext>();

        // Only seed if no participants exist yet
        if (await db.Participants.IgnoreQueryFilters().AnyAsync()) return;

        // ── Admin account ──────────────────────────────────────────────────────
        await participantService.RegisterParticipantAsync(new CreateParticipantDto
        {
            FirstName       = "System",
            LastName        = "Admin",
            Email           = "admin@communityevents.com",
            PhoneNumber     = "0000000000",
            Password        = "Admin@123",
            ConfirmPassword = "Admin@123"
        });

        var adminEntity = await db.Participants.IgnoreQueryFilters()
            .FirstAsync(p => p.Email == "admin@communityevents.com");
        adminEntity.Role = UserRole.Admin;
        await db.SaveChangesAsync();

        // ── Sample regular user ───────────────────────────────────────────────
        await participantService.RegisterParticipantAsync(new CreateParticipantDto
        {
            FirstName       = "Alice",
            LastName        = "Johnson",
            Email           = "alice@example.com",
            PhoneNumber     = "555-1001",
            Password        = "User@123",
            ConfirmPassword = "User@123"
        });

        // ── 8 Venues ──────────────────────────────────────────────────────────
        var v1 = await venueService.CreateVenueAsync(new CreateVenueDto
        {
            VenueName     = "City Convention Center",
            Address       = "123 Main Street, Downtown",
            Capacity      = 500,
            ContactPerson = "John Smith",
            PhoneNumber   = "555-1234"
        });

        var v2 = await venueService.CreateVenueAsync(new CreateVenueDto
        {
            VenueName     = "Tech Hub Auditorium",
            Address       = "456 Innovation Drive, Tech District",
            Capacity      = 200,
            ContactPerson = "Sarah Lee",
            PhoneNumber   = "555-5678"
        });

        var v3 = await venueService.CreateVenueAsync(new CreateVenueDto
        {
            VenueName     = "Grand Ballroom Hotel",
            Address       = "789 Luxury Avenue, City Centre",
            Capacity      = 800,
            ContactPerson = "Michael Chen",
            PhoneNumber   = "555-9012"
        });

        var v4 = await venueService.CreateVenueAsync(new CreateVenueDto
        {
            VenueName     = "Maker Space Studio",
            Address       = "22 Craft Lane, Creative Quarter",
            Capacity      = 80,
            ContactPerson = "Priya Patel",
            PhoneNumber   = "555-3456"
        });

        var v5 = await venueService.CreateVenueAsync(new CreateVenueDto
        {
            VenueName     = "Riverside Community Hall",
            Address       = "5 River Road, Eastside",
            Capacity      = 150,
            ContactPerson = "David Okonkwo",
            PhoneNumber   = "555-7890"
        });

        var v6 = await venueService.CreateVenueAsync(new CreateVenueDto
        {
            VenueName     = "University Lecture Theatre A",
            Address       = "1 Campus Drive, University Campus",
            Capacity      = 300,
            ContactPerson = "Dr. Emily Tan",
            PhoneNumber   = "555-2345"
        });

        var v7 = await venueService.CreateVenueAsync(new CreateVenueDto
        {
            VenueName     = "Rooftop Event Lounge",
            Address       = "99 Skyline Tower, Penthouse Level",
            Capacity      = 100,
            ContactPerson = "Marco Rivera",
            PhoneNumber   = "555-6789"
        });

        var v8 = await venueService.CreateVenueAsync(new CreateVenueDto
        {
            VenueName     = "Community Sports Arena",
            Address       = "15 Athletic Boulevard, Westpark",
            Capacity      = 1200,
            ContactPerson = "Fatima Hassan",
            PhoneNumber   = "555-0123"
        });

        // ── 8 Activities ──────────────────────────────────────────────────────
        var a1 = await activityService.CreateActivityAsync(new CreateActivityDto
        {
            ActivityName = "Opening Keynote",
            Description  = "Welcome address and strategic vision for the year",
            ActivityType = ActivityType.Talk
        });

        var a2 = await activityService.CreateActivityAsync(new CreateActivityDto
        {
            ActivityName = "Blazor & .NET Workshop",
            Description  = "Hands-on Blazor Server and WebAssembly development session",
            ActivityType = ActivityType.Workshop
        });

        var a3 = await activityService.CreateActivityAsync(new CreateActivityDto
        {
            ActivityName = "Networking Mixer",
            Description  = "Connect with fellow developers and tech professionals",
            ActivityType = ActivityType.Networking
        });

        var a4 = await activityService.CreateActivityAsync(new CreateActivityDto
        {
            ActivityName = "Coding Challenge",
            Description  = "Competitive algorithmic problem-solving game",
            ActivityType = ActivityType.Game
        });

        var a5 = await activityService.CreateActivityAsync(new CreateActivityDto
        {
            ActivityName = "Cloud Architecture Deep Dive",
            Description  = "Technical talk on AWS, Azure and GCP design patterns",
            ActivityType = ActivityType.Talk
        });

        var a6 = await activityService.CreateActivityAsync(new CreateActivityDto
        {
            ActivityName = "UI/UX Design Sprint",
            Description  = "Interactive workshop on modern interface design principles",
            ActivityType = ActivityType.Workshop
        });

        var a7 = await activityService.CreateActivityAsync(new CreateActivityDto
        {
            ActivityName = "Tech Trivia Night",
            Description  = "Fun trivia quiz covering history of technology and programming",
            ActivityType = ActivityType.Game
        });

        var a8 = await activityService.CreateActivityAsync(new CreateActivityDto
        {
            ActivityName = "Startup Pitch & Connect",
            Description  = "Entrepreneurs pitch ideas followed by structured networking",
            ActivityType = ActivityType.Networking
        });

        // ── 10 Events (varied dates, types, venues, activities) ───────────────
        var today = DateTime.UtcNow;

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Annual Tech Conference 2026",
            Description = "The biggest tech gathering of the year! Featuring keynotes from industry leaders, hands-on workshops on cutting-edge technologies, and extensive networking sessions. Perfect for developers, architects and tech enthusiasts.",
            EventDate   = today.AddDays(30),
            StartTime   = new TimeSpan(8, 30, 0),
            EndTime     = new TimeSpan(18, 0, 0),
            VenueIds    = [v1.VenueId, v3.VenueId],
            ActivityIds = [a1.ActivityId, a2.ActivityId, a3.ActivityId, a5.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Community Hackathon 2026",
            Description = "48-hour hackathon to build innovative solutions for local community problems. Form teams of up to 4 and compete for prizes worth $5,000. All skill levels welcome — from beginners to experts!",
            EventDate   = today.AddDays(15),
            StartTime   = new TimeSpan(10, 0, 0),
            EndTime     = new TimeSpan(22, 0, 0),
            VenueIds    = [v2.VenueId],
            ActivityIds = [a4.ActivityId, a3.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Blazor Server Masterclass",
            Description = "A full-day comprehensive deep dive into Blazor Server architecture, SignalR integration, component design patterns, and production deployment strategies with .NET 9.",
            EventDate   = today.AddDays(45),
            StartTime   = new TimeSpan(9, 0, 0),
            EndTime     = new TimeSpan(17, 0, 0),
            VenueIds    = [v6.VenueId],
            ActivityIds = [a2.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Startup Founders Meetup",
            Description = "Monthly meetup for startup founders, aspiring entrepreneurs and investors. Share experiences, pitch ideas and build partnerships in a relaxed rooftop setting.",
            EventDate   = today.AddDays(8),
            StartTime   = new TimeSpan(18, 0, 0),
            EndTime     = new TimeSpan(21, 0, 0),
            VenueIds    = [v7.VenueId],
            ActivityIds = [a8.ActivityId, a3.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Cloud & DevOps Summit",
            Description = "Expert talks on modern cloud infrastructure, CI/CD pipelines, Kubernetes, Terraform, and the future of DevOps practices. Includes live demo sessions.",
            EventDate   = today.AddDays(60),
            StartTime   = new TimeSpan(9, 0, 0),
            EndTime     = new TimeSpan(17, 30, 0),
            VenueIds    = [v3.VenueId],
            ActivityIds = [a5.ActivityId, a1.ActivityId, a3.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "UI/UX Design Bootcamp",
            Description = "Intensive one-day bootcamp covering user research, wireframing, prototyping with Figma, usability testing, and design system creation for modern web and mobile apps.",
            EventDate   = today.AddDays(22),
            StartTime   = new TimeSpan(10, 0, 0),
            EndTime     = new TimeSpan(16, 0, 0),
            VenueIds    = [v4.VenueId],
            ActivityIds = [a6.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Tech Trivia Championship",
            Description = "Test your knowledge of programming history, algorithms, famous bugs and tech trivia across 5 rounds. Teams of up to 3. Prizes for top 3 teams including Amazon gift cards!",
            EventDate   = today.AddDays(12),
            StartTime   = new TimeSpan(19, 0, 0),
            EndTime     = new TimeSpan(21, 30, 0),
            VenueIds    = [v5.VenueId],
            ActivityIds = [a7.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Women in Technology Forum",
            Description = "Celebrating women in tech with inspiring talks, panel discussions, and networking. Open to all genders — promoting diversity and inclusion in the technology sector.",
            EventDate   = today.AddDays(35),
            StartTime   = new TimeSpan(9, 30, 0),
            EndTime     = new TimeSpan(15, 30, 0),
            VenueIds    = [v6.VenueId],
            ActivityIds = [a1.ActivityId, a3.ActivityId, a8.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Open Source Contribution Day",
            Description = "A collaborative event where developers contribute to open source projects. Mentors on hand to help beginners make their first pull requests. Includes GitHub and OSS best practices workshop.",
            EventDate   = today.AddDays(50),
            StartTime   = new TimeSpan(10, 0, 0),
            EndTime     = new TimeSpan(18, 0, 0),
            VenueIds    = [v2.VenueId, v4.VenueId],
            ActivityIds = [a2.ActivityId, a4.ActivityId, a3.ActivityId]
        });

        await eventService.CreateEventAsync(new CreateEventDto
        {
            EventName   = "Data Science & AI Symposium",
            Description = "Full-day symposium on machine learning, deep learning, large language models, and responsible AI. Features hands-on ML labs, research paper presentations, and panel debates on AI ethics.",
            EventDate   = today.AddDays(75),
            StartTime   = new TimeSpan(8, 0, 0),
            EndTime     = new TimeSpan(19, 0, 0),
            VenueIds    = [v1.VenueId],
            ActivityIds = [a1.ActivityId, a5.ActivityId, a3.ActivityId, a8.ActivityId]
        });
    }
}
