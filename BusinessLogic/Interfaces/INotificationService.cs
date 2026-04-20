using System.Threading.Tasks;
using VaultTrack.Domains.ViewModels;

namespace VaultTrack.BusinessLogic.Interfaces
{
    public interface INotificationService
    {
        Task<NotificationVm> SendNotification(CreateNotificationVm model);
        Task<NotificationVm[]> GetUserNotifications(string userId, PaginationVm? paging);
        Task MarkAsRead(string id);
        Task DeleteNotification(string id);
    }
}
