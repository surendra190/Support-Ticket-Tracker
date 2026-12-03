
using Microsoft.AspNetCore.Mvc;
using SupportTicket.Api.DTOs;
using SupportTicket.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
namespace SupportTicket.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TicketsController : ControllerBase
{
    private readonly ITicketService _ticketService;

    public TicketsController(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    // GET: api/tickets?status=Open&search=login&page=1&pageSize=10
    [HttpGet]
    public async Task<ActionResult<PagedResponseDto<TicketResponseDto>>>
        GetAllTickets(
            [FromQuery] string? status,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 10)
    {
        if (page < 1)
        {
            return Problem(
                statusCode: 400,
                title: "Invalid page number",
                detail: "Page must be greater than 0.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            return Problem(
                statusCode: 400,
                title: "Invalid page size",
                detail: "PageSize must be between 1 and 100.");
        }

        try
        {
            var tickets = await _ticketService.GetAllTicketsAsync(
                status,
                search,
                page,
                pageSize);

            return Ok(tickets);
        }
        catch (ArgumentException ex)
        {
            return Problem(
                statusCode: 400,
                title: "Invalid filter",
                detail: ex.Message);
        }
    }

    // GET: api/tickets/1
    [HttpGet("{id:int}")]
    public async Task<ActionResult<TicketResponseDto>>
        GetTicketById(int id)
    {
        if (id <= 0)
        {
            return Problem(
                statusCode: 400,
                title: "Invalid ticket ID",
                detail: "Ticket ID must be greater than 0.");
        }

        var ticket = await _ticketService.GetTicketByIdAsync(id);

        if (ticket == null)
        {
            return Problem(
                statusCode: 404,
                title: "Ticket not found",
                detail: $"Ticket with ID {id} was not found.");
        }

        return Ok(ticket);
    }

    // POST: api/tickets
    [Authorize]
    [HttpPost]
    public async Task<ActionResult<TicketResponseDto>>
        CreateTicket([FromBody] CreateTicketDto request)
    {
        var ticket = await _ticketService.CreateTicketAsync(request);

        return CreatedAtAction(
            nameof(GetTicketById),
            new { id = ticket.Id },
            ticket);
    }

    // PUT: api/tickets/1
    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<TicketResponseDto>>
        UpdateTicket(int id, [FromBody] UpdateTicketDto request)
    {
        if (id <= 0)
        {
            return Problem(
                statusCode: 400,
                title: "Invalid ticket ID",
                detail: "Ticket ID must be greater than 0.");
        }

        var ticket = await _ticketService.UpdateTicketAsync(id, request);

        if (ticket == null)
        {
            return Problem(
                statusCode: 404,
                title: "Ticket not found",
                detail: $"Ticket with ID {id} was not found.");
        }

        return Ok(ticket);
    }

    // DELETE: api/tickets/1
    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTicket(int id)
    {
        if (id <= 0)
        {
            return Problem(
                statusCode: 400,
                title: "Invalid ticket ID",
                detail: "Ticket ID must be greater than 0.");
        }

        var deleted = await _ticketService.DeleteTicketAsync(id);

        if (!deleted)
        {
            return Problem(
                statusCode: 404,
                title: "Ticket not found",
                detail: $"Ticket with ID {id} was not found.");
        }

        return NoContent();
    }

        // GET: api/tickets/summary
    [HttpGet("summary")]
    public async Task<ActionResult<TicketSummaryDto>> GetTicketSummary()
    {
        var summary = await _ticketService.GetTicketSummaryAsync();

        return Ok(summary);
    }
}
