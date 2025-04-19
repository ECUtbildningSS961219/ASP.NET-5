using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;
using Business.Services;
using Domain.Models;
using System;

namespace AlphaV2.Hubs
{
    public class ChatHub : Hub
    {
        private readonly INotificationService _notificationService;

        public ChatHub(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        public async Task SendMessage(string senderId, string receiverId, string message)
        {
            await Clients.User(receiverId).SendAsync("ReceiveMessage", senderId, message);
            
            var notification = new NotificationModel
            {
                Message = $"New message from {Context.User?.Identity?.Name}",
                Timestamp = DateTime.Now,
                AvatarUrl = null 
            };
            
            await _notificationService.AddAsync(notification);
            await Clients.User(receiverId).SendAsync("ReceiveNotification", notification);
        }

        public async Task JoinChat(string userId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, userId);
        }

        public async Task LeaveChat(string userId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, userId);
        }
    }
} 