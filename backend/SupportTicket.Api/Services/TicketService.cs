
using SupportTicket.Api.DTOs;
using SupportTicket.Api.Models;
using SupportTicket.Api.Repositories.Interfaces;
using SupportTicket.Api.Services.Interfaces;

namespace SupportTicket.Api.Services;

public class TicketService : ITicketService
{
    private readonly ITicketRepository _repository;

    public TicketService(ITicketRepository repository)
    {
        _repository = repository;
    }

    // GET ALL TICKETS WITH FILTERING AND PAGINATION
    public async Task<PagedResponseDto<TicketResponseDto>>
        GetAllTicketsAsync(
            string? status,
            string? search,
            int page,
            int pageSize)
    {
        page = Math.Max(page, 1);
        pageSize = Math.Clamp(pageSize, 1, 100);

        var tickets = await _repository.GetAllAsync();

        // Status filtering
        if (!string.IsNullOrWhiteSpace(status))
        {
            if (!Enum.TryParse<TicketStatus>(
                status, true, out var parsedStatus)
                || !Enum.IsDefined(parsedStatus))
            {
                throw new ArgumentException(
                    $"Invalid ticket status: {status}");
            }

            tickets = tickets
                .Where(t => t.Status == parsedStatus)
                .ToList();
        }

        // Title search
        if (!string.IsNullOrWhiteSpace(search))
        {
            tickets = tickets
                .Where(t => t.Title.Contains(
                    search.Trim(),
                    StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // Sort newest first
        tickets = tickets
            .OrderByDescending(t => t.CreatedAt)
            .ToList();

        var totalRecords = tickets.Count;

        // Pagination
        var pagedTickets = tickets
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToResponse)
            .ToList();

        return new PagedResponseDto<TicketResponseDto>
        {
            Items = pagedTickets,
            Page = page,
            PageSize = pageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize)
        };
    }

    // GET TICKET BY ID
    public async Task<TicketResponseDto?> GetTicketByIdAsync(
        int id)
    {
        var ticket = await _repository.GetByIdAsync(id);

        if (ticket == null)
            return null;

        return MapToResponse(ticket);
    }

    // CREATE TICKET
    public async Task<TicketResponseDto> CreateTicketAsync(
        CreateTicketDto request)
    {
        var ticket = new Ticket
        {
            TicketNumber = GenerateTicketNumber(),
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            Status = TicketStatus.Open,
            CreatedAt = DateTime.UtcNow
        };

        var createdTicket = await _repository.AddAsync(ticket);

        await _repository.SaveChangesAsync();

        return MapToResponse(createdTicket);
    }

    // UPDATE TICKET
    public async Task<TicketResponseDto?> UpdateTicketAsync(
        int id,
        UpdateTicketDto request)
    {
        var ticket = await _repository.GetByIdAsync(id);

        if (ticket == null)
            return null;

        ticket.Title = request.Title;
        ticket.Description = request.Description;
        ticket.Status = request.Status;
        ticket.Priority = request.Priority;
        ticket.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        return MapToResponse(ticket);
    }

    // DELETE TICKET
    public async Task<bool> DeleteTicketAsync(int id)
    {
        var ticket = await _repository.GetByIdAsync(id);

        if (ticket == null)
            return false;

        await _repository.DeleteAsync(ticket);

        await _repository.SaveChangesAsync();

        return true;
    }

    // GENERATE UNIQUE TICKET NUMBER
    private static string GenerateTicketNumber()
    {
        return $"TKT-{DateTime.UtcNow:yyyyMMdd}-" +
               Guid.NewGuid().ToString("N")[..8].ToUpperInvariant();
    }

    // ENTITY TO RESPONSE DTO MAPPING
    private static TicketResponseDto MapToResponse(Ticket ticket)
    {
        return new TicketResponseDto
        {
            Id = ticket.Id,
            TicketNumber = ticket.TicketNumber,
            Title = ticket.Title,
            Description = ticket.Description,
            Status = ticket.Status,
            Priority = ticket.Priority,
            CreatedAt = ticket.CreatedAt,
            UpdatedAt = ticket.UpdatedAt
        };
    }


    public async Task<TicketSummaryDto> GetTicketSummaryAsync()
    {
    var statusCounts = await _repository.GetCountByStatusAsync();

    var priorityCounts = await _repository.GetCountByPriorityAsync();

    return new TicketSummaryDto
    {
        TotalTickets = statusCounts.Values.Sum(),
        ByStatus = statusCounts,
        ByPriority = priorityCounts
    };
    }

}
