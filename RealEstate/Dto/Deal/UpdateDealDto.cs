namespace RealEstate.Dto.Deal
{
	public class UpdateDealDto
	{
		public int UnitID { get; set; }
		public string DealType { get; set; }

		public decimal AgreedValue { get; set; }

		public DateTime ExpectedClosureDate { get; set; }

		public string Status { get; set; }
	}
}
