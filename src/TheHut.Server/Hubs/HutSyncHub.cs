using Microsoft.AspNetCore.SignalR;

namespace TheHut.Server.Hubs;

public class HutSyncHub : Hub
{
    public async Task JoinHousehold(string householdKey)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, string.IsNullOrWhiteSpace(householdKey) ? "default" : householdKey);
    }
}
