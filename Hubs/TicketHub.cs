using Microsoft.AspNetCore.SignalR;

namespace FixFlow.Hubs;

public class TicketHub : Hub
{
    public async Task SendTicketUpdate(string message)
    {
        await Clients.All.SendAsync("ReceiveTicketUpdate", message);
    }
}

