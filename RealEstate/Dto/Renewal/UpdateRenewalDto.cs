using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.Renewal
{
	public class UpdateRenewalDto
	{
		[Required]
		[Range(1, double.MaxValue)]
		public decimal ProposedValue { get; set; }

		[Required]
		public DateTime ProposedEndDate { get; set; }

		[Required]
		[RegularExpression("Offered|Accepted|Declined", ErrorMessage = "Invalid status")]
		public string Status { get; set; }
	}
}
