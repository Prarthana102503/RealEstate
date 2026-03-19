using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.Notification
{
	public class UpdateNotificationDto
	{
		[Required]
		public string Status { get; set; }
	}
}
