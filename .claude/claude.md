# Community Event Management System - Claude Prompts
## Blazor Server Application with PostgreSQL, N-Tier Architecture & Repository Pattern

**Assignment:** CET254 - Advanced Programming Assignment 1
**Technology Stack:** Blazor Server, PostgreSQL, Bootstrap, xUnit, bUnit
**Architecture:** N-Tier with Repository Pattern and SOLID Principles

---

## 📋 PROJECT OVERVIEW

### System Requirements
Create a web application for a Community Event Management System where:
- **Administrators** can create/manage events, participants, venues, and activities
- **Users** can register for events and view their registrations
- **Users** can view upcoming events and filter by date, venue, or activity type

### Database Schema
- **Events:** Event details (name, date, time, description)
- **Participants:** User information (name, email, phone)
- **Venues:** Location details (name, address, capacity)
- **Activities:** Available activities (workshops, talks, games)
- **Registrations:** Many-to-many junction table (Events ↔ Participants)
- **EventActivities:** Many-to-many junction table (Events ↔ Activities)
- **EventVenues:** Relationship table (Events ↔ Venues)

---

## 🎯 PHASE 1: PROJECT SETUP & ARCHITECTURE

### Prompt 1.1: Initialize Blazor Server Project Structure
```
Create a Blazor Server application project structure with the following N-tier architecture:

1. **Presentation Layer (Web):**
   - CommunityEventManagement.Web (Blazor Server)
   - Components folder for reusable Blazor components
   - Pages folder for Blazor pages
   - Shared folder for layout and navigation

2. **Business Logic Layer:**
   - CommunityEventManagement.Business
   - Services folder for business logic
   - DTOs (Data Transfer Objects) for data mapping
   - Validators using FluentValidation

3. **Data Access Layer:**
   - CommunityEventManagement.Data
   - Repository folder with Generic Repository pattern
   - DbContext configuration for Entity Framework Core
   - Migrations for database schema

4. **Domain/Models Layer:**
   - CommunityEventManagement.Domain
   - Entity models (Event, Participant, Venue, Activity, Registration)
   - Interfaces for repositories

5. **Testing Projects:**
   - CommunityEventManagement.Tests (xUnit)
   - CommunityEventManagement.Web.Tests (bUnit for Blazor components)

Configure:
- Dependency Injection in Program.cs
- Entity Framework Core with PostgreSQL
- Bootstrap as CSS framework
- JWT or session-based authentication
```

### Prompt 1.2: Database Configuration with Entity Framework Core
```
Set up Entity Framework Core with PostgreSQL for the Community Event Management System:

1. Create DbContext class with DbSets for:
   - Events
   - Participants
   - Venues
   - Activities
   - Registrations
   - EventActivities
   - EventVenues

2. Configure relationships in OnModelCreating:
   - Events has many Activities (many-to-many via EventActivities)
   - Events has many Participants (many-to-many via Registrations)
   - Events has many Venues (via EventVenues)
   - Registrations include RegistrationDate and Status
   - Configure proper foreign keys and cascade delete rules

3. Add data annotations for validation:
   - Required fields
   - String lengths
   - Date validations
   - Unique constraints where needed

4. Create initial migration:
   - Use "dotnet ef migrations add InitialCreate"
   - Use "dotnet ef database update"

Include connection string in appsettings.json pointing to PostgreSQL
```

---

## 🏗️ PHASE 2: DOMAIN MODELS & INTERFACES

### Prompt 2.1: Define Entity Models
```
Create domain models for the Community Event Management System with proper OOP principles:

Models needed:
1. Event
   - EventId (Guid)
   - EventName (string)
   - Description (string)
   - EventDate (DateTime)
   - StartTime (TimeSpan)
   - EndTime (TimeSpan)
   - CreatedDate (DateTime)
   - Status (enum: Scheduled, Ongoing, Completed, Cancelled)
   - Navigation properties: Participants, Activities, Venues

2. Participant
   - ParticipantId (Guid)
   - FirstName (string)
   - LastName (string)
   - Email (string)
   - PhoneNumber (string)
   - RegistrationDate (DateTime)
   - Navigation properties: Events

3. Venue
   - VenueId (Guid)
   - VenueName (string)
   - Address (string)
   - Capacity (int)
   - ContactPerson (string)
   - PhoneNumber (string)
   - Navigation properties: Events

4. Activity
   - ActivityId (Guid)
   - ActivityName (string)
   - Description (string)
   - ActivityType (enum: Workshop, Talk, Game, Networking)
   - Navigation properties: Events

5. Registration
   - RegistrationId (Guid)
   - EventId (Guid)
   - ParticipantId (Guid)
   - RegistrationDate (DateTime)
   - Status (enum: Registered, CheckedIn, Cancelled)
   - Navigation properties: Event, Participant

Include:
- Proper constructors
- Properties with validation
- ToString() methods
- Audit fields (CreatedDate, ModifiedDate, IsActive)
```

### Prompt 2.2: Create Repository Interfaces
```
Design repository interfaces following the Generic Repository Pattern and SOLID principles:

1. IRepository<T> (Generic Interface)
   - Methods: GetById, GetAll, Add, Update, Delete, SaveAsync, GetPagedAsync
   - Support for filtering using IQueryable
   - Include method for eager loading related entities

2. Event-specific: IEventRepository
   - GetUpcomingEvents()
   - GetEventsByVenue()
   - GetEventsByActivity()
   - GetEventsByDateRange()
   - GetEventWithDetails()

3. Participant-specific: IParticipantRepository
   - GetByEmail()
   - GetParticipantRegistrations()
   - GetActiveParticipants()

4. Registration-specific: IRegistrationRepository
   - GetEventRegistrations()
   - GetParticipantRegistrations()
   - GetRegistrationsByStatus()
   - CheckParticipantRegistration()

5. Venue-specific: IVenueRepository
   - GetAvailableVenues()
   - GetVenuesByCapacity()

6. Activity-specific: IActivityRepository
   - GetActivitiesByType()
   - GetEventActivities()

Include:
- Proper async/await patterns
- Specification pattern for complex queries
- Unit of Work pattern for transaction management
```

---

## 💼 PHASE 3: REPOSITORY PATTERN IMPLEMENTATION

### Prompt 3.1: Implement Generic Repository
```
Implement the Generic Repository Pattern with Entity Framework Core:

1. Create GenericRepository<T> class:
   - Constructor accepting DbContext
   - GetById(id) - async method
   - GetAll() - returns IQueryable for composition
   - Add(entity) - async save
   - Update(entity) - track changes
   - Delete(id) - soft delete with IsActive flag
   - SaveAsync() - commit to database
   - GetPagedAsync(pageNumber, pageSize) - pagination support
   - Include(navigationProperty) - eager loading

2. Implement proper exception handling:
   - DbUpdateException
   - DbUpdateConcurrencyException
   - InvalidOperationException

3. Add logging using Microsoft.Extensions.Logging

4. Implement specifications for complex queries:
   - BaseSpecification class
   - Specification for filtering and including related data

Use async/await throughout for database operations
```

### Prompt 3.2: Implement Specific Repositories
```
Create specific repository implementations for each entity:

Implement these repositories inheriting from GenericRepository:
1. EventRepository
   - GetUpcomingEventsAsync() - filter by EventDate > Now
   - GetEventsByVenueAsync(venueId) - with related data
   - GetEventsByActivityAsync(activityId) - with filtering
   - GetEventsByDateRangeAsync(startDate, endDate)
   - GetEventWithAllDetailsAsync(eventId) - include all related entities
   - SearchEventsAsync(searchTerm) - search by name or description

2. ParticipantRepository
   - GetByEmailAsync(email) - with uniqueness check
   - GetParticipantRegistrationsAsync(participantId)
   - GetActiveParticipantsAsync()
   - GetParticipantCountByEventAsync(eventId)

3. RegistrationRepository
   - GetEventRegistrationsAsync(eventId) - with participant details
   - GetParticipantRegistrationsAsync(participantId)
   - GetRegistrationsByStatusAsync(status)
   - CheckDuplicateRegistrationAsync(eventId, participantId)
   - GetRegistrationStatsAsync(eventId)

4. VenueRepository
   - GetAvailableVenuesAsync(requiredCapacity)
   - GetVenueCapacityCheckAsync(venueId, requiredCapacity)

5. ActivityRepository
   - GetActivitiesByTypeAsync(activityType)
   - GetEventActivitiesAsync(eventId)

Each repository should:
- Use dependency injection for DbContext and Logger
- Implement caching where appropriate
- Support async operations
- Handle edge cases and null checks
```

### Prompt 3.3: Implement Unit of Work Pattern
```
Implement the Unit of Work Pattern for managing multiple repositories:

1. Create IUnitOfWork interface:
   - Properties for: EventRepository, ParticipantRepository, RegistrationRepository, 
     VenueRepository, ActivityRepository
   - Methods: SaveAsync(), BeginTransactionAsync(), CommitAsync(), RollbackAsync()
   - Dispose pattern implementation

2. Create UnitOfWork implementation:
   - Constructor accepting DbContext
   - Lazy initialization of repositories
   - Transaction management
   - Proper async handling
   - Rollback on exceptions

3. Register in Dependency Injection:
   - Scoped lifetime for DbContext and UnitOfWork
   - Factory registration for repositories

Use this pattern in business services to coordinate multiple repository operations
```

---

## 🎨 PHASE 4: BUSINESS LOGIC LAYER & SERVICES

### Prompt 4.1: Create Service Interfaces (SOLID Principles)
```
Design service interfaces applying SOLID principles:

1. IEventService
   - CreateEventAsync(CreateEventDto)
   - UpdateEventAsync(UpdateEventDto)
   - DeleteEventAsync(eventId)
   - GetEventAsync(eventId)
   - GetAllEventsAsync()
   - GetUpcomingEventsAsync()
   - SearchEventsAsync(searchTerm)
   - FilterEventsAsync(EventFilterDto)

2. IParticipantService
   - RegisterParticipantAsync(CreateParticipantDto)
   - UpdateParticipantAsync(UpdateParticipantDto)
   - GetParticipantAsync(participantId)
   - GetParticipantByEmailAsync(email)
   - GetAllParticipantsAsync()

3. IRegistrationService
   - RegisterForEventAsync(registerDto)
   - CancelRegistrationAsync(registrationId)
   - GetEventRegistrationsAsync(eventId)
   - GetParticipantRegistrationsAsync(participantId)
   - CheckInParticipantAsync(registrationId)

4. IVenueService
   - CreateVenueAsync(CreateVenueDto)
   - GetAvailableVenuesAsync()
   - GetVenueCapacityAsync(venueId)

5. IActivityService
   - CreateActivityAsync(CreateActivityDto)
   - GetActivitiesByTypeAsync(type)
   - AddActivityToEventAsync(eventId, activityId)

Apply:
- Single Responsibility Principle (one reason to change)
- Open/Closed Principle (open for extension, closed for modification)
- Liskov Substitution Principle
- Interface Segregation Principle
- Dependency Inversion Principle
```

### Prompt 4.2: Implement Business Services
```
Implement the business services with proper validation and exception handling:

1. EventService implementation:
   - Constructor with IUnitOfWork and IMapper dependency
   - Business logic for event creation (validate dates, capacity)
   - Event filtering logic (date range, venue, activity type)
   - Automatic status management based on EventDate
   - Validation using FluentValidation rules
   - Error handling and logging

2. ParticipantService:
   - Participant registration logic
   - Email uniqueness validation
   - Phone number format validation
   - Prevent duplicate registrations
   - Activity tracking (creation, updates)

3. RegistrationService:
   - Validate event capacity before registration
   - Check for existing registrations
   - Manage registration status transitions
   - Generate registration confirmations
   - Handle cancellation business rules

4. VenueService:
   - Validate venue capacity against event requirements
   - Check venue availability for date
   - Track venue usage

5. ActivityService:
   - Manage activity-event relationships
   - Validate activity availability

Each service should:
- Use async/await for database operations
- Implement comprehensive error handling
- Use logging for audit trails
- Return DTOs (not entities)
- Validate input using FluentValidation
- Throw custom exceptions for business rule violations
```

### Prompt 4.3: Create DTOs and Validators
```
Create Data Transfer Objects (DTOs) for all entities:

DTOs needed:
1. Event DTOs:
   - CreateEventDto (without EventId, CreatedDate)
   - UpdateEventDto (with EventId)
   - EventDetailDto (with related Participant, Venue, Activity counts)
   - EventListDto (simplified for list view)
   - EventFilterDto (for search filters)

2. Participant DTOs:
   - CreateParticipantDto
   - UpdateParticipantDto
   - ParticipantDetailDto (with registration history)

3. Registration DTOs:
   - RegisterForEventDto
   - RegistrationDetailDto
   - RegistrationStatsDto

4. Venue & Activity DTOs:
   - CreateVenueDto, VenueDetailDto
   - CreateActivityDto, ActivityDetailDto

Implement validators using FluentValidation:
1. EventValidator:
   - EventName required, length 3-200
   - Description required, min 10 chars
   - EventDate must be future date
   - StartTime < EndTime
   - Participants registered < Venue capacity

2. ParticipantValidator:
   - Email valid format, unique
   - Phone format validation
   - FirstName and LastName required

3. RegistrationValidator:
   - EventId and ParticipantId required
   - Check participant not already registered
   - Check event not full
   - Check event date hasn't passed

Use Fluent API for clear, readable validations
```

### Prompt 4.4: Configure AutoMapper
```
Set up AutoMapper for object mapping between entities and DTOs:

Create mapping profiles:
1. EventMappingProfile:
   - Event ↔ CreateEventDto
   - Event ↔ UpdateEventDto
   - Event → EventDetailDto (include participant count, activities)
   - Event → EventListDto (minimal properties)

2. ParticipantMappingProfile:
   - Participant ↔ CreateParticipantDto
   - Participant → ParticipantDetailDto (include registrations)

3. RegistrationMappingProfile:
   - Registration ↔ RegisterForEventDto
   - Registration → RegistrationDetailDto (include event and participant info)

4. VenueMappingProfile:
   - Venue ↔ CreateVenueDto
   - Venue → VenueDetailDto

5. ActivityMappingProfile:
   - Activity ↔ CreateActivityDto
   - Activity → ActivityDetailDto

Features to use:
- ForMember for custom mappings
- Include related entity mappings
- Use ValueConverter for enums if needed
- Configure automapping for unmapped properties
```

---

## 🏛️ PHASE 5: PRESENTATION LAYER (BLAZOR COMPONENTS)

### Prompt 5.1: Create Blazor Components with Bootstrap
```
Build Blazor Server components with Bootstrap styling:

Components to create:

1. **Shared Layout:**
   - MainLayout.razor - navbar, footer, theme switching
   - NavMenu.razor - responsive navigation (Admin/User menu)
   - LoadingSpinner.razor - reusable loading indicator

2. **Event Components:**
   - EventList.razor - display all events with Bootstrap grid
   - EventDetail.razor - detailed event view with related data
   - EventForm.razor - create/edit event form with validation
   - EventFilter.razor - advanced filter panel (date, venue, activity)
   - EventCard.razor - card component for event display

3. **Participant Components:**
   - ParticipantList.razor - admin view of all participants
   - ParticipantForm.razor - registration form
   - ParticipantProfile.razor - user profile view
   - MyRegistrations.razor - user's registered events

4. **Registration Components:**
   - RegistrationForm.razor - register for event
   - RegistrationList.razor - admin view of all registrations
   - CheckInComponent.razor - mark attendance
   - RegistrationStats.razor - show event statistics

5. **Admin Components:**
   - VenueManagement.razor - CRUD for venues
   - ActivityManagement.razor - CRUD for activities
   - EventAnalytics.razor - dashboard with charts

6. **Common Components:**
   - ConfirmDialog.razor - confirmation modal
   - AlertMessage.razor - Bootstrap alert component
   - PaginationControl.razor - pagination component
   - FormInput.razor - reusable input with validation

Use:
- Bootstrap 5 grid system
- Bootstrap classes for responsive design
- Data binding and event handlers
- Component parameters for reusability
- EditForm with DataAnnotationsValidator
- ValidationMessage for field-level errors
- Bootstrap modals for dialogs
```

### Prompt 5.2: Create Blazor Pages
```
Create main Blazor pages for navigation and routing:

Pages needed:

1. **Public Pages:**
   - Pages/Index.razor - home page with featured events
   - Pages/Events/Events.razor - all events list with filters
   - Pages/Events/EventDetail.razor - individual event details
   - Pages/Register.razor - user registration page
   - Pages/Login.razor - authentication page (if applicable)

2. **User Pages:**
   - Pages/MyEvents.razor - my registrations
   - Pages/Profile.razor - user profile
   - Pages/CheckIn.razor - check-in for attended events

3. **Admin Pages:**
   - Pages/Admin/Dashboard.razor - admin overview
   - Pages/Admin/Events/Index.razor - manage events
   - Pages/Admin/Events/Create.razor - create event
   - Pages/Admin/Events/Edit.razor - edit event
   - Pages/Admin/Participants.razor - manage participants
   - Pages/Admin/Registrations.razor - manage registrations
   - Pages/Admin/Venues.razor - manage venues
   - Pages/Admin/Activities.razor - manage activities
   - Pages/Admin/Analytics.razor - reports and statistics

4. **Error Pages:**
   - Pages/Error.razor - error handling page
   - Pages/NotFound.razor - 404 page

Features:
- Use @page directive for routing
- Implement @layout for custom layouts
- Use cascading parameters for shared state
- Handle loading and error states
- Implement proper authorization checks
```

### Prompt 5.3: Implement Authentication & Authorization
```
Set up authentication and authorization for the Blazor Server application:

1. User roles:
   - Admin: Full access to create/manage events, participants
   - User: Can register for events, view own registrations
   - Guest: Can view events only

2. Authentication flow:
   - Login page with email/password
   - Use AuthenticationStateProvider
   - Store user claims (UserId, Role, Email)
   - Implement logout functionality
   - Cookie-based authentication

3. Authorization attributes:
   - [Authorize(Roles = "Admin")] for admin pages
   - [Authorize] for user pages
   - Allow anonymous for public pages

4. Components:
   - Create LoginComponent for login form
   - Create LogoutButton for navbar
   - Create RoleBasedComponent to show/hide based on role
   - AuthorizeView for conditional rendering

5. Security:
   - Implement CSRF token protection
   - Hash passwords using bcrypt or similar
   - Validate all user inputs
   - Implement rate limiting on login
```

---

## ✅ PHASE 6: TESTING

### Prompt 6.1: Unit Tests with xUnit for Business Logic
```
Create comprehensive unit tests using xUnit for business services:

Test structure:
- Create CommunityEventManagement.Tests project
- Use Moq for mocking dependencies
- Use FluentAssertions for assertions
- Organize tests by service class

Tests for EventService:
1. CreateEventAsync
   - Should create event with valid data
   - Should throw validation exception with invalid data
   - Should throw exception when venue capacity insufficient
   - Should set correct status for future events

2. GetUpcomingEventsAsync
   - Should return only future events
   - Should return events in date order
   - Should filter by venue correctly
   - Should return empty list when no upcoming events

3. FilterEventsAsync
   - Should filter by date range
   - Should filter by venue
   - Should filter by activity type
   - Should combine multiple filters correctly

Tests for RegistrationService:
1. RegisterForEventAsync
   - Should register participant successfully
   - Should throw exception for duplicate registration
   - Should throw exception when event is full
   - Should throw exception when event date has passed
   - Should set initial status as Registered

2. CancelRegistrationAsync
   - Should cancel existing registration
   - Should throw exception for non-existent registration
   - Should update status to Cancelled

3. GetEventRegistrationsAsync
   - Should return all registrations for event
   - Should include participant details
   - Should return empty list for event with no registrations

Tests for ParticipantService:
1. RegisterParticipantAsync
   - Should create new participant
   - Should throw exception for duplicate email
   - Should validate phone format
   - Should hash password if applicable

2. GetParticipantByEmailAsync
   - Should return participant by email
   - Should return null if not found
   - Should be case-insensitive

Each test should:
- Follow AAA pattern (Arrange, Act, Assert)
- Have clear, descriptive names
- Test one thing per test
- Use mocked dependencies
- Test both success and failure cases
- Test edge cases and boundary conditions

Use test fixtures for common setup
```

### Prompt 6.2: Unit Tests for Repository Pattern
```
Create unit tests for repository implementations:

Tests for GenericRepository<T>:
1. GetByIdAsync
   - Should retrieve entity by ID
   - Should return null for non-existent ID
   - Should include related entities when specified

2. GetAllAsync
   - Should return all entities
   - Should support filtering with Where
   - Should support ordering
   - Should support pagination

3. AddAsync
   - Should add entity to database
   - Should return added entity with ID
   - Should throw on duplicate key

4. UpdateAsync
   - Should update entity properties
   - Should track changes
   - Should throw for non-existent entity

5. DeleteAsync
   - Should soft delete (set IsActive = false)
   - Should throw for non-existent entity
   - Should not permanently remove data

Tests for EventRepository:
1. GetUpcomingEventsAsync
   - Should return only future events
   - Should include related entities
   - Should handle timezone considerations

2. GetEventsByVenueAsync
   - Should return events at specific venue
   - Should handle null venue ID

Tests for RegistrationRepository:
1. CheckDuplicateRegistrationAsync
   - Should detect duplicate registrations
   - Should return false for unique registrations

2. GetEventRegistrationsAsync
   - Should return all registrations for event
   - Should include participant details
   - Should handle pagination

Use mocking for DbContext using Moq or InMemory database for testing
```

### Prompt 6.3: Component Tests with bUnit for Blazor
```
Create component tests using bUnit for Blazor components:

Test structure:
- Create CommunityEventManagement.Web.Tests project
- Use bUnit for Blazor component testing
- Test component rendering, interaction, and lifecycle

Tests for EventList Component:
1. Rendering
   - Should render component without errors
   - Should display loading state
   - Should display events in grid/table
   - Should display empty message when no events

2. Event display
   - Should show event name, date, venue
   - Should format date correctly
   - Should truncate long descriptions
   - Should show registration button

3. Filtering
   - Should filter by date range
   - Should filter by venue
   - Should filter by activity
   - Should reset filters correctly

4. Pagination
   - Should paginate results
   - Should update when page changes
   - Should disable pagination buttons appropriately

Tests for EventForm Component:
1. Rendering
   - Should render form fields
   - Should show validation messages on submit
   - Should have date/time pickers

2. Validation
   - Should prevent submission with invalid data
   - Should show field-level error messages
   - Should enable submit button when valid

3. Submission
   - Should call callback on successful submit
   - Should display success message
   - Should handle submission errors gracefully

Tests for RegistrationForm Component:
1. Rendering
   - Should display registration form
   - Should show event details
   - Should show current participant count

2. Functionality
   - Should prevent registration when event full
   - Should prevent double registration
   - Should handle registration successfully
   - Should show confirmation message

Tests for Common Components:
1. ConfirmDialog
   - Should render modal
   - Should handle confirm/cancel actions

2. AlertMessage
   - Should display message with correct style
   - Should auto-dismiss if configured

Each test should:
- Use TestContext from bUnit
- Mock service dependencies
- Render component in test context
- Verify expected output
- Test user interactions with Find and Click
- Use WaitForAsyncOperations for async operations
- Verify component lifecycle methods
```

### Prompt 6.4: Integration Tests
```
Create integration tests to verify system components working together:

Integration tests:
1. Event creation workflow:
   - Create event through EventService
   - Verify event stored in database
   - Verify status set correctly
   - Verify related entities linked

2. Registration workflow:
   - Register participant
   - Verify registration saved
   - Verify participant limits enforced
   - Verify notification system triggered

3. Filter and search workflow:
   - Create multiple events
   - Apply various filters
   - Verify correct results returned
   - Verify pagination works

4. Admin operations:
   - Create admin user
   - Create event as admin
   - Modify event details
   - Delete event
   - Verify audit logs updated

5. End-to-end scenarios:
   - User registration → event registration → check-in
   - Event creation → invite users → manage registrations
   - Venue assignment → capacity checks → registration blocking

Use:
- Real database (or InMemory) for integration tests
- Separate test database
- DbContext factory pattern
- Transactional test cleanup
- Test data builders or factories for consistent test data
```

### Prompt 6.5: Test Coverage and Documentation
```
Create comprehensive test documentation:

1. Test Summary Document:
   - Overview of testing strategy
   - Test types: Unit, Integration, Component
   - Coverage metrics (target 80%+)
   - Known limitations

2. Test Results Report:
   - Total tests: [X]
   - Passed: [X]
   - Failed: [X]
   - Skipped: [X]
   - Coverage: [X]%

3. Test Evidence:
   - Screenshots of test runs
   - Coverage reports
   - Test execution logs
   - Build pipeline results

4. Areas tested:
   - Business logic (EventService, RegistrationService, etc.)
   - Repository pattern (CRUD operations)
   - Validation rules
   - Component rendering
   - User workflows
   - Error handling

Execute tests with: dotnet test
Generate coverage report: dotnet test /p:CollectCoverage=true
```

---

## 🎨 PHASE 7: DESIGN PATTERNS

### Prompt 7.1: Implement Design Patterns
```
Implement relevant design patterns in the application:

1. **Repository Pattern** (Already implemented)
   - Generic repository for CRUD operations
   - Specific repositories for complex queries
   - Unit of Work for transaction management

2. **Factory Pattern**
   - ServiceFactory for creating services
   - Use in Dependency Injection configuration
   - Create EventFactory for building complex Event objects

3. **Strategy Pattern**
   - Different validation strategies for different event types
   - Different notification strategies (Email, SMS)
   - Different filtering strategies for advanced search

4. **Observer Pattern**
   - Event notifications when registrations change
   - Status change notifications
   - Email notifications on event updates

5. **Singleton Pattern**
   - Configuration service
   - Logging service
   - Cache service for event listings

6. **Decorator Pattern**
   - Add logging to service methods
   - Add caching to repository methods
   - Add validation decorators

7. **Specification Pattern**
   - For complex database queries
   - Encapsulate query logic
   - Example: GetUpcomingEventsSpecification, GetEventsByVenueSpecification

8. **Adapter Pattern**
   - Adapt external email service to application interface
   - Adapt different database providers

Implementation approach:
- Choose 3-4 most relevant patterns
- Implement them where they solve real problems
- Document where patterns are used
- Ensure SOLID principles are maintained
- Don't over-engineer with unnecessary patterns
```

### Prompt 7.2: Implement Caching Strategy
```
Add caching to improve application performance:

Caching implementation:
1. Configure in-memory cache in Program.cs:
   - services.AddMemoryCache()
   - services.AddDistributedMemoryCache() (for scalability)

2. Cache scenarios:
   - Cache event list for 5 minutes
   - Cache venue list (rarely changes)
   - Cache activity types (static data)
   - Invalidate on create/update
   - Cache user registrations for session

3. Implement cache helper:
   - CacheService with Get, Set, Remove, Clear methods
   - Automatic expiration times
   - Cache key generation

4. Add to repositories:
   - Check cache before database query
   - Update cache on create/update/delete
   - Implement cache invalidation

5. Use decorator pattern:
   - CachedEventRepository wraps EventRepository
   - Transparent caching layer
   - Easy to enable/disable

Benefits:
- Reduce database hits
- Improve page load times
- Better user experience
- Reduced server load
```

---

## 📊 PHASE 8: UML DIAGRAMS

### Prompt 8.1: Class Diagram
```
Create a comprehensive UML Class Diagram showing:

1. **Entity Classes:**
   - Event (properties: EventId, EventName, Description, EventDate, StartTime, EndTime, Status, CreatedDate)
   - Participant (properties: ParticipantId, FirstName, LastName, Email, PhoneNumber)
   - Venue (properties: VenueId, VenueName, Address, Capacity)
   - Activity (properties: ActivityId, ActivityName, Description, ActivityType)
   - Registration (properties: RegistrationId, RegistrationDate, Status)

2. **Service Classes:**
   - EventService (methods: CreateEvent, UpdateEvent, GetEvent, GetUpcomingEvents, FilterEvents)
   - ParticipantService (methods: RegisterParticipant, GetParticipant, UpdateParticipant)
   - RegistrationService (methods: RegisterForEvent, CancelRegistration)
   - VenueService
   - ActivityService

3. **Repository Classes:**
   - IRepository<T> (interface with CRUD methods)
   - GenericRepository<T> (implements IRepository<T>)
   - EventRepository, ParticipantRepository, RegistrationRepository
   - IUnitOfWork (interface)
   - UnitOfWork (implementation)

4. **DTO Classes:**
   - CreateEventDto, UpdateEventDto, EventDetailDto
   - CreateParticipantDto, ParticipantDetailDto
   - RegisterForEventDto

5. **Relationships:**
   - Event has many Participants (many-to-many via Registration)
   - Event has many Activities (many-to-many via EventActivity)
   - Event has one Venue
   - Participant has many Registrations
   - Service classes depend on Repository interfaces
   - Repositories depend on DbContext

Include:
- Class names and properties
- Method signatures with return types
- Visibility modifiers (+, -, #)
- Relationships (inheritance, composition, aggregation)
- Multiplicity indicators (1, *, 0..1)
- Interface implementation indicators (<<interface>>)
- Dependency relationships

Use standard UML notation
```

### Prompt 8.2: Use Case Diagram
```
Create UML Use Case Diagram showing:

1. **Actors:**
   - Guest (unauthenticated user)
   - User (registered participant)
   - Administrator

2. **Use Cases for Guest:**
   - View Events List
   - View Event Details
   - Search/Filter Events
   - Register as Participant

3. **Use Cases for User:**
   - Login
   - View My Profile
   - Register for Event
   - Cancel Event Registration
   - View My Registrations
   - Check-In to Event
   - View Event Details
   - Logout

4. **Use Cases for Administrator:**
   - Login
   - Create Event
   - Update Event
   - Delete Event
   - Create Venue
   - Manage Venues
   - Create Activity
   - Manage Activities
   - View All Participants
   - View Event Registrations
   - View Event Analytics
   - Export Event Reports
   - Manage User Roles

5. **System:**
   - Community Event Management System

6. **Relationships:**
   - Include relationships (e.g., Login << extends >> Create Event)
   - Extend relationships where applicable
   - Generalization (Administrator extends User)

Include:
- Clear use case names (verb + noun)
- Actor interactions
- System boundaries
- Both primary and secondary flows
```

### Prompt 8.3: Sequence Diagram
```
Create multiple UML Sequence Diagrams showing:

1. **User Registration Flow:**
   Actors/Objects: Guest, UI, RegistrationService, ParticipantRepository, Database
   - Guest enters registration data
   - UI calls RegisterParticipantAsync
   - Service validates data
   - Repository saves to database
   - Return success/error message

2. **Event Registration Flow:**
   Actors: User, UI, RegistrationService, EventRepository, RegistrationRepository, Database
   - User selects "Register for Event"
   - Service checks event capacity
   - Service checks for duplicate registration
   - Service creates Registration record
   - Repository saves to database
   - Return confirmation

3. **Event Creation (Admin) Flow:**
   Actors: Admin, UI, EventService, EventRepository, VenueRepository, Database
   - Admin fills event form
   - Service validates event data
   - Check venue availability
   - Save event to database
   - Return confirmation with EventId

4. **Event Filtering Flow:**
   Actors: User, UI, EventService, EventRepository, Database
   - User applies filters (date, venue, activity)
   - Service creates filter specification
   - Repository queries database with filters
   - Return filtered results to UI

5. **Check-In Flow:**
   Actors: Admin, UI, RegistrationService, RegistrationRepository, Database
   - Admin selects participant
   - System verifies registration
   - Update registration status to CheckedIn
   - Save to database
   - Return confirmation

For each diagram include:
- Participant boxes at top
- Lifelines (vertical dashed lines)
- Message calls (arrows with labels)
- Activation boxes (rectangles on lifelines)
- Return messages (dashed arrows)
- Notes explaining complex interactions
- Return values where applicable
- Decision points (alt fragments) for conditional logic

Diagrams should show:
- Synchronous and asynchronous calls
- Error handling paths
- Database transactions
- Service interactions
```

---

## 📹 PHASE 9: DEMONSTRATION VIDEO

### Prompt 9.1: Create Video Demonstration Script
```
Script for 10-minute demonstration video:

**Content to demonstrate (in order):**

**Intro (0:30)**
- Project name and overview
- Key technologies used (Blazor, PostgreSQL, Bootstrap)

**Architecture Overview (1:00)**
- Show project structure
- Highlight N-tier architecture
- Repository pattern implementation
- Show layers: Presentation, Business, Data, Domain

**Database Schema (0:45)**
- Show PostgreSQL tables
- Explain relationships (1-to-many, many-to-many)
- Show sample data

**User Features (3:00)**

1. Home Page (0:30)
   - Featured events
   - Navigation menu
   - Responsive design with Bootstrap

2. Event Listing and Filtering (1:00)
   - Display all events
   - Filter by date range
   - Filter by venue
   - Filter by activity type
   - Search functionality

3. Event Details (0:45)
   - Show full event information
   - Display activities
   - Show venue details
   - Display participant count
   - Show registration button

4. User Registration (0:45)
   - Sign up form
   - Validation messages
   - Confirmation

**User Registration Flow (1:00)**
- Select event
- Click register
- Confirm registration
- View "My Registrations"
- Show confirmation details

**Admin Features (2:30)**

1. Admin Dashboard (0:30)
   - Overview statistics
   - Recent activity
   - Quick action buttons

2. Event Management (0:45)
   - Create event form
   - Form validation
   - Save to database
   - Edit event
   - Delete event

3. Participant Management (0:30)
   - View all participants
   - Filter/search
   - View participant details

4. Registration Management (0:45)
   - View all registrations
   - Filter by event
   - Check-in functionality
   - View registration status

5. Venue & Activity Management (0:30)
   - Create/manage venues
   - Create/manage activities

**Code Highlights (1:30)**

1. Repository Pattern (0:30)
   - Show IRepository interface
   - Show EventRepository implementation
   - Explain generic CRUD operations

2. SOLID Principles (0:30)
   - Show service interfaces (Single Responsibility)
   - Dependency Injection (Dependency Inversion)
   - Service implementation

3. Validation (0:30)
   - Show FluentValidation rules
   - Demonstrate validation messages in UI
   - Error handling

**Testing (0:45)**

1. Unit Tests (0:30)
   - Show test project structure
   - Run xUnit tests
   - Show test coverage report
   - Explain test scenarios

2. Component Tests (0:15)
   - Show bUnit test examples
   - Highlight component testing approach

**Design Patterns (0:45)**

- Repository Pattern (explained)
- Caching implementation
- Factory Pattern for services
- Strategy Pattern for filtering
- Specification Pattern for queries

**Closing (0:30)**
- Summary of features
- Technology stack review
- Code quality highlights
- Final demo run-through

**Tips for recording:**
- Speak clearly and concisely
- Show actual working application
- Highlight key features mentioned in marking criteria
- Point out where SOLID, design patterns, and architecture are implemented
- Show code snippets when discussing implementation
- Use screen recording with good resolution
- Edit out mistakes or long pauses
- Add captions if speaking too fast
```

---

## 📋 SUBMISSION CHECKLIST

### Deliverables Checklist:
- [ ] **Source Code (Solution folder)**
  - [ ] Blazor Server project compiles without errors
  - [ ] PostgreSQL database setup script
  - [ ] All project layers organized correctly
  - [ ] appsettings.json configured with PostgreSQL connection
  - [ ] Dependency injection properly configured

- [ ] **Documentation (Documentation folder)**
  - [ ] UML Class Diagram (professional quality)
  - [ ] UML Use Case Diagram
  - [ ] UML Sequence Diagrams (3-5 key flows)
  - [ ] Test Documentation
    - [ ] Test plan and test cases
    - [ ] Screenshots of test execution
    - [ ] Code coverage report (target 80%+)
    - [ ] Test results summary

- [ ] **Video Demonstration**
  - [ ] Uploaded to Panopto in designated folder
  - [ ] Named: "StudentID_Surname_Forename"
  - [ ] Duration: Under 10 minutes
  - [ ] Clear audio and video quality
  - [ ] Demonstrates all major features
  - [ ] Shows code highlights (architecture, patterns, SOLID)

- [ ] **Zip Submission**
  - [ ] Folder structure: SURNAME_Forename/
    - [ ] Solution/ (source code)
    - [ ] Documentation/ (UML and testing docs)
    - [ ] STUDENTID_Surname_Forename.txt (Panopto link)
  - [ ] Zipped in .zip format only
  - [ ] All files readable and not corrupt

### Quality Checklist:
- [ ] Code follows C# naming conventions
- [ ] All public methods documented with XML comments
- [ ] SOLID principles applied throughout
- [ ] Repository pattern correctly implemented
- [ ] N-tier architecture properly layered
- [ ] Bootstrap styling applied consistently
- [ ] Validation implemented comprehensively
- [ ] Error handling appropriate
- [ ] Unit tests have good coverage
- [ ] Component tests for main Blazor components
- [ ] Async/await used appropriately
- [ ] Null checks and defensive programming
- [ ] No hardcoded values or magic strings
- [ ] Configuration externalized in appsettings.json
- [ ] Logging implemented
- [ ] Database migrations included

---

## 🚀 QUICK START COMMANDS

```bash
# Create solution structure
dotnet new sln -n CommunityEventManagement
dotnet new blazorserver -n CommunityEventManagement.Web
dotnet new classlib -n CommunityEventManagement.Business
dotnet new classlib -n CommunityEventManagement.Data
dotnet new classlib -n CommunityEventManagement.Domain
dotnet new xunit -n CommunityEventManagement.Tests
dotnet new xunit -n CommunityEventManagement.Web.Tests

# Add projects to solution
dotnet sln add .

# Install NuGet packages
dotnet add CommunityEventManagement.Data package Microsoft.EntityFrameworkCore.PostgreSQL
dotnet add CommunityEventManagement.Data package Microsoft.EntityFrameworkCore.Design
dotnet add package FluentValidation
dotnet add package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add CommunityEventManagement.Tests package Moq
dotnet add CommunityEventManagement.Tests package FluentAssertions
dotnet add CommunityEventManagement.Web.Tests package bunit

# Run migrations
dotnet ef migrations add InitialCreate -p CommunityEventManagement.Data
dotnet ef database update -p CommunityEventManagement.Data

# Run tests
dotnet test

# Run application
dotnet run --project CommunityEventManagement.Web
```

---

## 📚 REFERENCE RESOURCES

- Entity Framework Core: https://docs.microsoft.com/en-us/ef/core/
- Blazor Documentation: https://docs.microsoft.com/en-us/aspnet/core/blazor/
- FluentValidation: https://fluentvalidation.net/
- AutoMapper: https://automapper.org/
- xUnit: https://xunit.net/
- bUnit: https://bunit.dev/
- SOLID Principles: https://en.wikipedia.org/wiki/SOLID
- Design Patterns: https://refactoring.guru/design-patterns
- UML Diagrams: https://www.uml-diagrams.org/

---

## 📝 NOTES

This prompt file serves as a comprehensive guide for developing your Community Event Management System assignment. Each prompt is designed to be used with Claude to generate specific implementations. Feel free to adjust the prompts based on your specific requirements or to ask for clarifications on any aspect.

**Good luck with your assignment!** 🎉

---

**Created:** June 2026
**Version:** 1.0
**For:** CET254 - Advanced Programming Assignment 1
**Technology:** Blazor Server, PostgreSQL, C#, .NET
