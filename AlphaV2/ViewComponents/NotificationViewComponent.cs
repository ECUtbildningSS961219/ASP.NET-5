using Business.Services;
using Domain.Models;
using Microsoft.AspNetCore.Mvc;

public class NotificationViewComponent : ViewComponent
{
    private readonly INotificationService _notificationService;

    public NotificationViewComponent(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var notifications = await _notificationService.GetAdminNotificationsAsync();

        if (TempData.ContainsKey("NotificationMessage"))
        {
            notifications.Insert(0, new NotificationModel
            {
                Message = TempData["NotificationMessage"]?.ToString(),
                Timestamp = DateTime.Now,
                AvatarUrl = null 
            });
        }

        return View("Default", notifications);
    }
}
