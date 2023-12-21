using ArcGis.Billing.Api.Models;
using Microsoft.AspNetCore.SignalR;

namespace ArcGis.Billing.Api.Hubs;

public class VehicleHub : Hub
{
    public Task BroadcastPing(VehiclePing ping) => Clients.All.SendAsync("vehiclePing", ping);
}
