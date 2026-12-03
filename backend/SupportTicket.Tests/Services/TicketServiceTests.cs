using Moq;
using SupportTicket.Api.DTOs;
using SupportTicket.Api.Models;
using SupportTicket.Api.Repositories.Interfaces;
using SupportTicket.Api.Services;
using Xunit;

namespace SupportTicket.Tests.Services;

public class TicketServiceTests
{
    private readonly Mock<ITicketRepository> _repositoryMock;
    private readonly TicketService _ticketService;

    public TicketServiceTests()
    {
        _repositoryMock = new Mock<ITicketRepository>();
        _ticketService = new TicketService(_repositoryMock.Object);
    }

    // TEST 1: CREATE TICKET
    [Fact]
    public async Task CreateTicketAsync_ShouldCreateTicketWithOpenStatus()
    {
        // Arrange
        var request = new CreateTicketDto
        {
            Title = "Login issue",
            Description = "Unable to login",
            Priority = TicketPriority.High
        };

        _repositoryMock
            .Setup(r => r.AddAsync(It.IsAny<Ticket>()))
            .ReturnsAsync((Ticket ticket) =>
            {
                ticket.Id = 1;
                return ticket;
            });

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _ticketService.CreateTicketAsync(request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Login issue", result.Title);
        Assert.Equal(TicketPriority.High, result.Priority);
        Assert.Equal(TicketStatus.Open, result.Status);
        Assert.StartsWith("TKT-", result.TicketNumber);

        _repositoryMock.Verify(
            r => r.AddAsync(It.IsAny<Ticket>()),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    // TEST 2: FILTER TICKETS BY STATUS
    [Fact]
    public async Task GetAllTicketsAsync_ShouldReturnOnlyMatchingStatus()
    {
        // Arrange
        var tickets = new List<Ticket>
        {
            CreateTicket(1, "Login issue", TicketStatus.Open),
            CreateTicket(2, "Payment issue", TicketStatus.Closed),
            CreateTicket(3, "API issue", TicketStatus.Open)
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(tickets);

        // Act
        var result = await _ticketService.GetAllTicketsAsync(
            "Open",
            null,
            1,
            10);

        // Assert
        Assert.Equal(2, result.TotalRecords);
        Assert.Equal(2, result.Items.Count);

        Assert.All(
            result.Items,
            ticket => Assert.Equal(TicketStatus.Open, ticket.Status));
    }

    // TEST 3: INVALID STATUS FILTER
    [Fact]
    public async Task GetAllTicketsAsync_ShouldThrowExceptionForInvalidStatus()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Ticket>());

        // Act & Assert
        var exception = await Assert.ThrowsAsync<ArgumentException>(
            () => _ticketService.GetAllTicketsAsync(
                "InvalidStatus",
                null,
                1,
                10));

        Assert.Contains("Invalid ticket status", exception.Message);
    }

    // TEST 4: SEARCH TICKETS BY TITLE
    [Fact]
    public async Task GetAllTicketsAsync_ShouldFilterTicketsByTitle()
    {
        // Arrange
        var tickets = new List<Ticket>
        {
            CreateTicket(1, "Login issue", TicketStatus.Open),
            CreateTicket(2, "Payment failure", TicketStatus.Open),
            CreateTicket(3, "Login not working", TicketStatus.Closed)
        };

        _repositoryMock
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(tickets);

        // Act
        var result = await _ticketService.GetAllTicketsAsync(
            null,
            "login",
            1,
            10);

        // Assert
        Assert.Equal(2, result.TotalRecords);
        Assert.All(
            result.Items,
            ticket => Assert.Contains(
                "login",
                ticket.Title,
                StringComparison.OrdinalIgnoreCase));
    }

    // TEST 5: UPDATE TICKET
    [Fact]
    public async Task UpdateTicketAsync_ShouldUpdateExistingTicket()
    {
        // Arrange
        var existingTicket = CreateTicket(
            1,
            "Old title",
            TicketStatus.Open);

        var request = new UpdateTicketDto
        {
            Title = "Updated title",
            Description = "Updated description",
            Status = TicketStatus.InProgress,
            Priority = TicketPriority.Critical
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingTicket);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _ticketService.UpdateTicketAsync(1, request);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated title", result.Title);
        Assert.Equal("Updated description", result.Description);
        Assert.Equal(TicketStatus.InProgress, result.Status);
        Assert.Equal(TicketPriority.Critical, result.Priority);
        Assert.NotNull(result.UpdatedAt);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    // TEST 6: DELETE TICKET
    [Fact]
    public async Task DeleteTicketAsync_ShouldDeleteExistingTicket()
    {
        // Arrange
        var ticket = CreateTicket(1, "Delete me", TicketStatus.Open);

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(ticket);

        _repositoryMock
            .Setup(r => r.DeleteAsync(ticket))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        // Act
        var result = await _ticketService.DeleteTicketAsync(1);

        // Assert
        Assert.True(result);

        _repositoryMock.Verify(
            r => r.DeleteAsync(ticket),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);
    }

    // TEST 7: DELETE NON-EXISTING TICKET
    [Fact]
    public async Task DeleteTicketAsync_ShouldReturnFalseWhenTicketDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Ticket?)null);

        // Act
        var result = await _ticketService.DeleteTicketAsync(999);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    // TEST 8: GET TICKET SUMMARY
    [Fact]
    public async Task GetTicketSummaryAsync_ShouldReturnCorrectSummary()
    {
        // Arrange
        var statusCounts = new Dictionary<string, int>
        {
            ["Open"] = 5,
            ["InProgress"] = 3,
            ["Resolved"] = 2,
            ["Closed"] = 1
        };

        var priorityCounts = new Dictionary<string, int>
        {
            ["Low"] = 2,
            ["Medium"] = 4,
            ["High"] = 3,
            ["Critical"] = 2
        };

        _repositoryMock
            .Setup(r => r.GetCountByStatusAsync())
            .ReturnsAsync(statusCounts);

        _repositoryMock
            .Setup(r => r.GetCountByPriorityAsync())
            .ReturnsAsync(priorityCounts);

        // Act
        var result = await _ticketService.GetTicketSummaryAsync();

        // Assert
        Assert.Equal(11, result.TotalTickets);
        Assert.Equal(statusCounts, result.ByStatus);
        Assert.Equal(priorityCounts, result.ByPriority);
    }

    // TEST 9: GET NON-EXISTING TICKET
    [Fact]
    public async Task GetTicketByIdAsync_ShouldReturnNullWhenNotFound()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(999))
            .ReturnsAsync((Ticket?)null);

        // Act
        var result = await _ticketService.GetTicketByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    // HELPER METHOD
    private static Ticket CreateTicket(
        int id,
        string title,
        TicketStatus status)
    {
        return new Ticket
        {
            Id = id,
            TicketNumber = $"TKT-20261203-{id:D8}",
            Title = title,
            Description = "Test description",
            Status = status,
            Priority = TicketPriority.Medium,
            CreatedAt = DateTime.UtcNow
        };
    }
}