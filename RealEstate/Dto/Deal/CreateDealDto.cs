namespace RealEstate.Dto.Deal
{
	public class CreateDealDto
	{
		public int LeadID { get; set; }

		public int UnitID { get; set; }

		public string DealType { get; set; }

		public DateTime ExpectedClosureDate { get; set; }

		public decimal AgreedValue { get; set; }
	}
}
