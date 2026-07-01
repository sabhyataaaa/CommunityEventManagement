namespace CommunityEventManagement.Business.Exceptions;

/// <summary>Base exception for all business rule violations.</summary>
public class BusinessException : Exception
{
    public BusinessException(string message) : base(message) { }
    public BusinessException(string message, Exception innerException) : base(message, innerException) { }
}

/// <summary>Thrown when a participant attempts to register for an event they are already registered for.</summary>
public class DuplicateRegistrationException : BusinessException
{
    public DuplicateRegistrationException() : base("Participant is already registered for this event.") { }
}

/// <summary>Thrown when an event has reached its maximum capacity.</summary>
public class EventFullException : BusinessException
{
    public EventFullException() : base("This event has reached its maximum capacity.") { }
}

/// <summary>Thrown when attempting to register for an event that has already passed.</summary>
public class EventExpiredException : BusinessException
{
    public EventExpiredException() : base("Cannot register for an event that has already passed.") { }
}

/// <summary>Thrown when an entity is not found in the data store.</summary>
public class NotFoundException : BusinessException
{
    public NotFoundException(string entityName, Guid id)
        : base($"{entityName} with ID '{id}' was not found.") { }
}
