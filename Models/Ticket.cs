using FixFlow.Models.Enums;
using FixFlow.Data;

namespace FixFlow.Models;

public class Ticket
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public TicketCategory Category { get; set; }

    public string Location { get; set; } = string.Empty;

    public TicketStatus Status { get; set; }

    public TicketPriority Priority { get; set; }

    public string ReporterId { get; set; } = string.Empty;
    public virtual ApplicationUser? Reporter { get; set; }

    public string? AssignedTechnicianId { get; set; }
    public virtual ApplicationUser? AssignedTechnician { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? ResolvedAt { get; set; }

    public string? ResolutionNotes { get; set; }

    public virtual ICollection<TicketStatusHistory> StatusHistory { get; set; } = new List<TicketStatusHistory>();
}
