using System.Security.Claims;
using FixFlow.Data;
using FixFlow.Models;
using FixFlow.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace FixFlow.Services;

public class TicketService(ApplicationDbContext dbContext)
{
    // Staff see every ticket; Reporters only see their own.
    public async Task<List<Ticket>> GetTicketsForUserAsync(ClaimsPrincipal user, CancellationToken cancellationToken = default)
    {
        var query = dbContext.Tickets
            .Include(t => t.StatusHistory)
            .Include(t => t.AssignedTechnician)
            .OrderByDescending(t => t.CreatedAt)
            .AsNoTracking();

        if (!user.IsInRole("Staff"))
        {
            var userId = user.FindFirstValue(ClaimTypes.NameIdentifier);
            query = query.Where(t => t.ReporterId == userId);
        }

        return await query.ToListAsync(cancellationToken);
    }

    public async Task<Ticket?> GetTicketByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await dbContext.Tickets
            .Include(t => t.StatusHistory)
            .Include(t => t.Reporter)
            .Include(t => t.AssignedTechnician)
            .AsNoTracking()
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
        string? resolutionNotes = null,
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
        {
            ticket.ResolvedAt = ticket.ResolvedAt ?? DateTime.UtcNow;
            ticket.ResolutionNotes = resolutionNotes;
        }
        else
        {
            ticket.ResolvedAt = null;
            ticket.ResolutionNotes = null;
        }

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

    public async Task UpdateTicketPriorityAsync(
        int ticketId,
        TicketPriority priority,
        CancellationToken cancellationToken = default)
    {
        var ticket = await dbContext.Tickets
            .FirstOrDefaultAsync(t => t.Id == ticketId, cancellationToken);

        if (ticket is null)
            throw new InvalidOperationException($"Ticket {ticketId} not found.");

        ticket.Priority = priority;
        await dbContext.SaveChangesAsync(cancellationToken);
    }
}

