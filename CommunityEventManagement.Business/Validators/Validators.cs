using CommunityEventManagement.Business.DTOs;
using FluentValidation;

namespace CommunityEventManagement.Business.Validators;

/// <summary>FluentValidation rules for event creation and update.</summary>
public class CreateEventValidator : AbstractValidator<CreateEventDto>
{
    public CreateEventValidator()
    {
        RuleFor(x => x.EventName)
            .NotEmpty().WithMessage("Event name is required.")
            .Length(3, 200).WithMessage("Event name must be between 3 and 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Description is required.")
            .MinimumLength(10).WithMessage("Description must be at least 10 characters.");

        RuleFor(x => x.EventDate)
            .NotEmpty()
            .GreaterThan(DateTime.UtcNow).WithMessage("Event date must be in the future.");

        RuleFor(x => x.EndTime)
            .GreaterThan(x => x.StartTime).WithMessage("End time must be after start time.");
    }
}

/// <summary>FluentValidation rules for participant registration.</summary>
public class CreateParticipantValidator : AbstractValidator<CreateParticipantDto>
{
    public CreateParticipantValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("First name is required.")
            .MaximumLength(100);

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("Last name is required.")
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress().WithMessage("A valid email address is required.");

        RuleFor(x => x.PhoneNumber)
            .Matches(@"^[\+]?[(]?[0-9]{3}[)]?[-\s\.]?[0-9]{3}[-\s\.]?[0-9]{4,6}$")
            .WithMessage("Invalid phone number format.")
            .When(x => !string.IsNullOrEmpty(x.PhoneNumber));

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(6).WithMessage("Password must be at least 6 characters.");

        RuleFor(x => x.ConfirmPassword)
            .Equal(x => x.Password).WithMessage("Passwords do not match.");
    }
}

/// <summary>FluentValidation rules for venue creation.</summary>
public class CreateVenueValidator : AbstractValidator<CreateVenueDto>
{
    public CreateVenueValidator()
    {
        RuleFor(x => x.VenueName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Address)
            .NotEmpty()
            .MaximumLength(500);

        RuleFor(x => x.Capacity)
            .GreaterThan(0).WithMessage("Capacity must be greater than 0.");
    }
}

/// <summary>FluentValidation rules for activity creation.</summary>
public class CreateActivityValidator : AbstractValidator<CreateActivityDto>
{
    public CreateActivityValidator()
    {
        RuleFor(x => x.ActivityName)
            .NotEmpty()
            .MaximumLength(200);
    }
}

/// <summary>FluentValidation rules for event registration requests.</summary>
public class RegisterForEventValidator : AbstractValidator<RegisterForEventDto>
{
    public RegisterForEventValidator()
    {
        RuleFor(x => x.EventId)
            .NotEmpty().WithMessage("Event ID is required.");

        RuleFor(x => x.ParticipantId)
            .NotEmpty().WithMessage("Participant ID is required.");
    }
}
