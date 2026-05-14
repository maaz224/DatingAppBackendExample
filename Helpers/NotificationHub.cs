using DatingBackend.Models;
using DatingBackend.Dtos;
using Microsoft.AspNetCore.SignalR;
namespace DatingBackend.Helpers
{
    public class NotificationHub : Hub
    {
        public async Task SendMessage(string user, string message)
        {
            await Clients.All.SendAsync(user, message);
        }
    }
}
