using Microsoft.AspNetCore.SignalR;

namespace SignalRTest.Hubs
{
    public class ProgressHub : Hub
    {
        public async Task StartTask(string taskId)
        {
            await Clients.Caller.SendAsync("TaskStarted", taskId);
        }

        public async Task SendProgress(string connectionId, int percentage)
        {
            await Clients.Client(connectionId).SendAsync("ReceiveProgress", percentage);
        }

        public async Task BroadcastProgress(int percentage)
        {
            await Clients.All.SendAsync("ReceiveProgress", percentage);
        }

        public override async Task OnConnectedAsync()
        {
            await Clients.Caller.SendAsync("Connected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }
    }
}
