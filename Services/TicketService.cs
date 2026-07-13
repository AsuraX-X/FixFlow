using FixFlow.Data;
using FixFlow.Models;
using FixFlow.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FixFlow.Services;

public class TicketService(ApplicationDbContext dbContext)
{
    public async Task<List<Ticket>> GetAllTicketsAsync(CancellationToken cancellationToken = default)
    {
        return await dbContext.Tickets
            .Include(t => t.StatusHistory)
            .OrderByDescending(t => t.CreatedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Tickets
            .Include(t => t.StatusHistory)
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<Ticket> CreateTicketAsync(Ticket ticket, CancellationToken cancellationToken = default)
    {
        dbContext.Tickets.Add(ticket);
        await dbContext.SaveChangesAsync(cancellationToken);
        return ticket;
    }

    public async Task UpdateTicketStatusAsync(
        int ticketId,
        TicketStatus newStatus,
        string changedBy,
        CancellationToken cancellationToken = default)
    {
        var ticket = await dbContext.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);

        if (ticket is null)
            throw new InvalidOperationException($"Ticket {ticketId} not found.");

        var oldStatus = ticket.Status;
        if (oldStatus == newStatus)
            return;

        ticket.Status = newStatus;

        var history = new TicketStatusHistory
        {
            TicketId = ticket.Id,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            ChangedBy = changedBy,
            ChangedAt = DateTime.UtcNow
        };

        // Optional: keep resolved timestamps consistent
        if (newStatus == TicketStatus.Resolved)
            ticket.ResolvedAt = ticket.ResolvedAt ?? DateTime.UtcNow;
        else
            ticket.ResolvedAt = null;

        dbContext.TicketStatusHistories.Add(history);
        await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task AssignTicketAsync(
        int ticketId,
        string? assignedTechnicianId,
        CancellationToken cancellationToken = default)
    {
        var ticket = await dbContext.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);

        if (ticket is null)
            throw new InvalidOperationException($"Ticket {ticketId} not found.");

        ticket.AssignedTechnicianId = assignedTechnicianId;
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

