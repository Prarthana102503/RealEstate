using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.VendorAssignment
{
	public class CreateVendorAssignmentDto
	{
		[Required]
		public int RequestID { get; set; }

		[Required]
		public string VendorName { get; set; }
	}
}
