using System.Threading.Tasks;
using VaultTrack.Domains.ViewModels;

namespace VaultTrack.Controllers
{
    public class NotificationController
    {
        // POST api/notification/send
        public Task<NotificationVm> SendNotification(CreateNotificationVm model) => throw new System.NotImplementedException();

        // GET api/notification/user/{userId}
        public Task<NotificationVm[]> GetUserNotifications(string userId, PaginationVm? paging) => throw new System.NotImplementedException();

        // POST api/notification/{id}/mark-read
        public Task MarkAsRead(string id) => throw new System.NotImplementedException();

        // DELETE api/notification/{id}
        public Task DeleteNotification(string id) => throw new System.NotImplementedException();
    }
}
