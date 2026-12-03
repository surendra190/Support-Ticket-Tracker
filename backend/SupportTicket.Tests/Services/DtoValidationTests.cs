using System.ComponentModel.DataAnnotations;
using SupportTicket.Api.DTOs;
using Xunit;

namespace SupportTicket.Tests.Services;

public class DtoValidationTests
{
    [Fact]
    public void CreateTicketDto_WithEmptyTitle_ShouldFailValidation()
    {
        // Arrange
        var dto = new CreateTicketDto
        {
            Title = "",
            Description = "Test description"
        };

        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            true);

        // Assert
        Assert.False(isValid);
        Assert.Contains(results, r =>
            r.MemberNames.Contains(nameof(dto.Title)));
    }

    [Fact]
    public void CreateTicketDto_WithTitleExceeding200Characters_ShouldFailValidation()
    {
        // Arrange
        var dto = new CreateTicketDto
        {
            Title = new string('A', 201),
            Description = "Test description"
        };

        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            true);

        // Assert
        Assert.False(isValid);
    }

    [Fact]
    public void CreateTicketDto_WithValidData_ShouldPassValidation()
    {
        // Arrange
        var dto = new CreateTicketDto
        {
            Title = "Login issue",
            Description = "Unable to login to application",
            Priority = SupportTicket.Api.Models.TicketPriority.High
        };

        var results = new List<ValidationResult>();

        // Act
        var isValid = Validator.TryValidateObject(
            dto,
            new ValidationContext(dto),
            results,
            true);

        // Assert
        Assert.True(isValid);
        Assert.Empty(results);
    }
}