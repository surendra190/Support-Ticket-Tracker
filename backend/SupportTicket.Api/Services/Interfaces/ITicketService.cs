using SupportTicket.Api.DTOs;

namespace SupportTicket.Api.Services.Interfaces;

public interface ITicketService
{
    Task<PagedResponseDto<TicketResponseDto>> GetAllTicketsAsync(
        string? status,
        string? search,
        int page,
        int pageSize);

    Task<TicketResponseDto?> GetTicketByIdAsync(int id);

    Task<TicketResponseDto> CreateTicketAsync(
        CreateTicketDto request);

    Task<TicketResponseDto?> UpdateTicketAsync(
        int id,
        UpdateTicketDto request);

    Task<bool> DeleteTicketAsync(int id);

    Task<TicketSummaryDto> GetTicketSummaryAsync();
}