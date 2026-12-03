using Microsoft.EntityFrameworkCore;
using SupportTicket.Api.Data;
using SupportTicket.Api.Models;
using SupportTicket.Api.Repositories.Interfaces;

namespace SupportTicket.Api.Repositories;

public class TicketRepository : ITicketRepository
{
    private readonly AppDbContext _context;

    public TicketRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Ticket?> GetByIdAsync(int id)
    {
        return await _context.Tickets
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<List<Ticket>> GetAllAsync()
    {
        return await _context.Tickets
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<Ticket> AddAsync(Ticket ticket)
    {
        await _context.Tickets.AddAsync(ticket);

        return ticket;
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public Task DeleteAsync(Ticket ticket)
    {
        _context.Tickets.Remove(ticket);
        return Task.CompletedTask;
    }

    
    public async Task<Dictionary<string, int>> GetCountByStatusAsync()
    {
        return await _context.Tickets
        .GroupBy(t => t.Status)
        .Select(g => new
        {
            Status = g.Key,
            Count = g.Count()
        })
        .ToDictionaryAsync(
            x => x.Status.ToString(),
            x => x.Count);
    }

    public async Task<Dictionary<string, int>> GetCountByPriorityAsync()
    {
        return await _context.Tickets
        .GroupBy(t => t.Priority)
        .Select(g => new
        {
            Priority = g.Key,
            Count = g.Count()
        })
        .ToDictionaryAsync(
            x => x.Priority.ToString(),
            x => x.Count);
    }

}