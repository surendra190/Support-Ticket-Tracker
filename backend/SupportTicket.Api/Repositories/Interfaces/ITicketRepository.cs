
using SupportTicket.Api.Models;

namespace SupportTicket.Api.Repositories.Interfaces;

public interface ITicketRepository
{
    Task<Ticket?> GetByIdAsync(int id);

    Task<List<Ticket>> GetAllAsync();

    Task<Ticket> AddAsync(Ticket ticket);

    Task DeleteAsync(Ticket ticket);

    Task SaveChangesAsync();

    Task<Dictionary<string, int>> GetCountByStatusAsync();

    Task<Dictionary<string, int>> GetCountByPriorityAsync();

}
