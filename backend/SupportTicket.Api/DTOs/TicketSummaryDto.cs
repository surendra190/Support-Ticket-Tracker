
namespace SupportTicket.Api.DTOs;

public class TicketSummaryDto
{
    public int TotalTickets { get; set; }

    public Dictionary<string, int> ByStatus { get; set; } = new();

    public Dictionary<string, int> ByPriority { get; set; } = new();
}
