namespace RealEstate.Dto.SiteVisit
{
	public class SiteVisitDto
	{
		public int VisitID { get; set; }

		public int LeadID { get; set; }

		public DateTime VisitDate { get; set; }

		public int AgentID { get; set; }

		public string Notes { get; set; }
	}
}
