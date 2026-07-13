using Microsoft.AspNetCore.SignalR;
using FixFlow.Hubs;

namespace FixFlow.Services;

public class TicketHubService(IHubContext<TicketHub> hubContext)
{
    public Task SendTicketUpdate(string message, CancellationToken cancellationToken = default)
    {
        return hubContext.Clients.All.SendAsync("ReceiveTicketUpdate", message, cancellationToken);
    }

    public Task SendStatusChange(int ticketId, string oldStatus, string newStatus, CancellationToken cancellationToken = default)
    {
        return hubContext.Clients.All.SendAsync(
            "ReceiveStatusChange",
            new { ticketId, oldStatus, newStatus },
            cancellationToken);
    }
}

