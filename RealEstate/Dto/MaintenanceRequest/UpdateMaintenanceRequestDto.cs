using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.MaintenanceRequest
{
	public class UpdateMaintenanceRequestDto
	{
		[Required]
		public string Status { get; set; }
	}
}
