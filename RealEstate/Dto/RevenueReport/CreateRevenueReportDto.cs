using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.RevenueReport
{
	public class CreateRevenueReportDto
	{

		[Required]
		public string Scope { get; set; }

		[Required]
		public string Metrics { get; set; }
		}
}
