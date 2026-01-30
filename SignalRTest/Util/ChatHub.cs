using Microsoft.AspNetCore.SignalR;
using System;

namespace SignalRTest.Util
{
    public class ChatHub : Hub
    {
        // Envia mensagem para todos os clientes conectados
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }

        // Envia mensagem para um usuário específico
        public async Task SendMessageToUser(string connectionId, string user, string message)
        {
            await Clients.Client(connectionId).SendAsync("ReceiveMessage", user, message);
        }

        // Notifica quando alguém entra
        public override async Task OnConnectedAsync()
        {
            await Clients.All.SendAsync("UserConnected", Context.ConnectionId);
            await base.OnConnectedAsync();
        }

        // Notifica quando alguém sai
        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            await Clients.All.SendAsync("UserDisconnected", Context.ConnectionId);
            await base.OnDisconnectedAsync(exception);
        }
    }
}
