using System.ComponentModel.DataAnnotations;
using SupportTicket.Api.Models;

namespace SupportTicket.Api.DTOs;

public class UpdateTicketDto
{
    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(4000)]
    public string Description { get; set; } = string.Empty;

    [EnumDataType(typeof(TicketStatus))]
    public TicketStatus Status { get; set; }

    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority Priority { get; set; }
}
