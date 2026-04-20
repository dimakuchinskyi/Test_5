using System;
using System.Threading.Tasks;
using VaultTrack.BusinessLogic.Interfaces;
using VaultTrack.Domains.ViewModels;
using VaultTrack.Repositories.Services;

namespace VaultTrack.BusinessLogic.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ISupabaseService _repo;

        public NotificationService(ISupabaseService repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        public async Task<NotificationVm> SendNotification(CreateNotificationVm model)
        {
            await Task.CompletedTask;
            return new NotificationVm
            {
                NotificationId = Guid.NewGuid().ToString(),
                UserId = model.UserId,
                Title = model.Title,
                Body = model.Body,
                IsRead = false,
                CreatedAt = DateTimeOffset.UtcNow
            };
        }

        public async Task<NotificationVm[]> GetUserNotifications(string userId, PaginationVm? paging)
        {
            await Task.CompletedTask;
            return Array.Empty<NotificationVm>();
        }

        public async Task MarkAsRead(string id)
        {
            await Task.CompletedTask;
        }

        public async Task DeleteNotification(string id)
        {
            await Task.CompletedTask;
        }
    }
}
