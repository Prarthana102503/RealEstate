using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.RevenueReport
{
	public class RevenueReportDto
	{
		public int ReportID { get; set; }

		public string Scope { get; set; }

		public string Metrics { get; set; }

		public DateTime GeneratedDate { get; set; }
	}
}
