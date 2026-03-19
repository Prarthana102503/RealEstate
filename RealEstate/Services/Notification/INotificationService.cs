using RealEstate.Dto.Notification;

namespace RealEstate.Services.Notification
{
	public interface INotificationService
	{
		Task<NotificationDto> CreateNotification(CreateNotificationDto dto);

		Task<List<NotificationDto>> GetNotifications();

		Task<NotificationDto> GetNotificationById(int id);

		Task<NotificationDto> MarkAsRead(int id, UpdateNotificationDto dto);

		Task<bool> DeleteNotification(int id);
	}
}
