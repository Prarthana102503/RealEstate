using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.Lead
{
	public class CreateLeadDto
	{
		public int PropertyID { get; set; }
		public string CustomerName { get; set; }

		[EmailAddress(ErrorMessage = ("Enter your registered email"))]
		public string ContactInfo { get; set; }
		public string InterestType { get; set; }
	}
}
