using AutoMapper;
using CommunityEventManagement.Business.DTOs;
using CommunityEventManagement.Business.Exceptions;
using CommunityEventManagement.Business.Mapping;
using CommunityEventManagement.Business.Services;
using CommunityEventManagement.Domain.Interfaces;
using CommunityEventManagement.Domain.Models;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;

namespace CommunityEventManagement.Tests.Services;

/// <summary>
/// Unit tests for ParticipantService.
/// Tests registration, authentication, and duplicate email detection.
/// </summary>
public class ParticipantServiceTests
{
    private readonly Mock<IUnitOfWork> _uow;
    private readonly IMapper _mapper;
    private readonly ParticipantService _sut;

    public ParticipantServiceTests()
    {
        _uow = new Mock<IUnitOfWork>(MockBehavior.Strict);

        var config = new MapperConfiguration(cfg =>
        {
            cfg.AddProfile<ParticipantMappingProfile>();
        });
        _mapper = config.CreateMapper();
        _sut = new ParticipantService(_uow.Object, _mapper, NullLogger<ParticipantService>.Instance);
    }

    [Fact]
    public async Task RegisterParticipant_WhenEmailAlreadyExists_ThrowsBusinessException()
    {
        // Arrange
        var dto = new CreateParticipantDto
        {
            FirstName = "Jane",
            LastName = "Doe",
            Email = "jane@test.com",
            Password = "Password123",
            ConfirmPassword = "Password123"
        };

        _uow.Setup(u => u.Participants.EmailExistsAsync("jane@test.com")).ReturnsAsync(true);

        // Act & Assert
        await Assert.ThrowsAsync<BusinessException>(() => _sut.RegisterParticipantAsync(dto));
    }

    [Fact]
    public async Task RegisterParticipant_WithValidData_HashesPasswordAndSaves()
    {
        // Arrange
        var dto = new CreateParticipantDto
        {
            FirstName = "John",
            LastName = "Smith",
            Email = "john@test.com",
            Password = "SecurePass123",
            ConfirmPassword = "SecurePass123"
        };

        Participant? saved = null;
        _uow.Setup(u => u.Participants.EmailExistsAsync(dto.Email)).ReturnsAsync(false);
        _uow.Setup(u => u.Participants.AddAsync(It.IsAny<Participant>()))
            .Callback<Participant>(p => saved = p)
            .Returns(Task.CompletedTask);
        _uow.Setup(u => u.SaveAsync()).ReturnsAsync(1);

        // Act
        var result = await _sut.RegisterParticipantAsync(dto);

        // Assert
        result.Email.Should().Be("john@test.com");
        saved.Should().NotBeNull();
        saved!.PasswordHash.Should().NotBeNullOrEmpty();
        saved.PasswordHash.Should().NotBe("SecurePass123"); // must be hashed
    }

    [Fact]
    public async Task Authenticate_WithWrongPassword_ReturnsNull()
    {
        // Arrange
        var loginDto = new LoginDto { Email = "bob@test.com", Password = "WrongPass" };
        var participant = new Participant
        {
            Email = "bob@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("CorrectPass"),
            FirstName = "Bob",
            LastName = "Jones"
        };

        _uow.Setup(u => u.Participants.GetByEmailAsync("bob@test.com")).ReturnsAsync(participant);

        // Act
        var result = await _sut.AuthenticateAsync(loginDto);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task Authenticate_WithCorrectPassword_ReturnsMappedParticipant()
    {
        // Arrange
        const string rawPassword = "CorrectPass123";
        var loginDto = new LoginDto { Email = "carol@test.com", Password = rawPassword };
        var participant = new Participant
        {
            ParticipantId = Guid.NewGuid(),
            Email = "carol@test.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(rawPassword),
            FirstName = "Carol",
            LastName = "White",
            Registrations = []
        };

        _uow.Setup(u => u.Participants.GetByEmailAsync("carol@test.com")).ReturnsAsync(participant);

        // Act
        var result = await _sut.AuthenticateAsync(loginDto);

        // Assert
        result.Should().NotBeNull();
        result!.Email.Should().Be("carol@test.com");
        result.FullName.Should().Be("Carol White");
    }

    [Fact]
    public async Task GetParticipant_WhenNotFound_ReturnsNull()
    {
        // Arrange
        var id = Guid.NewGuid();
        _uow.Setup(u => u.Participants.GetByIdAsync(id)).ReturnsAsync((Participant?)null);

        // Act
        var result = await _sut.GetParticipantAsync(id);

        // Assert
        result.Should().BeNull();
    }
}
