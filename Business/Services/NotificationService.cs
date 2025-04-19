using Data.Contexts;
using Data.Entities;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Services
{
    public interface INotificationService
    {
        Task AddAsync(NotificationModel model);
        Task<List<NotificationModel>> GetAdminNotificationsAsync();
        Task ClearAdminNotificationsAsync();
    }
    public class NotificationService : INotificationService
    {
        private readonly DataContext _context;

        public NotificationService(DataContext context)
        {
            _context = context;
        }

        public async Task AddAsync(NotificationModel model)
        {
            var entity = new NotificationEntity
            {
                Message = model.Message ?? string.Empty,
                Timestamp = model.Timestamp,
                AvatarUrl = model.AvatarUrl ?? string.Empty
            };

            _context.Notifications.Add(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<List<NotificationModel>> GetAdminNotificationsAsync()
        {
            return await _context.Notifications
                .OrderByDescending(n => n.Timestamp)
                .Select(n => new NotificationModel
                {
                    Id = n.Id,
                    Message = n.Message,
                    Timestamp = n.Timestamp,
                    AvatarUrl = n.AvatarUrl
                })
                .ToListAsync();
        }

        public async Task ClearAdminNotificationsAsync()
        {
            var notifications = await _context.Notifications.ToListAsync();
            _context.Notifications.RemoveRange(notifications);
            await _context.SaveChangesAsync();
        }
    }
}