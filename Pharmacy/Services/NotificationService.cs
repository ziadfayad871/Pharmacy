using Microsoft.AspNetCore.SignalR;
using Pharmacy.Application.Services;
using Pharmacy.Domain.Entities;
using Pharmacy.Domain.Interfaces;
using Pharmacy.Hubs;

namespace Pharmacy.Services
{
    public class NotificationService : INotificationService
    {
        private readonly IRepository<Notifications> _notifRepo;
        private readonly IHubContext<PharmacyHub> _hubContext;

        public NotificationService(IRepository<Notifications> notifRepo, IHubContext<PharmacyHub> hubContext)
        {
            _notifRepo = notifRepo;
            _hubContext = hubContext;
        }

        public void Send(string title, string message)
        {
            try
            {
                var notif = new Notifications
                {
                    Title = title,
                    Message = message,
                    IsRead = false,
                    CreatedAt = DateTime.Now
                };
                _notifRepo.Add(notif);
                _notifRepo.Save();

                _ = _hubContext.Clients.All.SendAsync("NotificationReceived", new
                {
                    title = notif.Title,
                    message = notif.Message,
                    time = notif.CreatedAt.ToString("g")
                });
            }
            catch
            {
            }
        }
    }
}
