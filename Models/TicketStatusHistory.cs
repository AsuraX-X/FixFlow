using FixFlow.Models.Enums;

namespace FixFlow.Models;

public class TicketStatusHistory
{
    public int Id { get; set; }

    public int TicketId { get; set; }
    public virtual Ticket? Ticket { get; set; }

    public TicketStatus OldStatus { get; set; }

    public TicketStatus NewStatus { get; set; }

    public string ChangedBy { get; set; } = string.Empty;

    public DateTime ChangedAt { get; set; }
}
