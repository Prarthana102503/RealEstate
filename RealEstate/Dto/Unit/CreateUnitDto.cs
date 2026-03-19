using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.Unit
{
	public class CreateUnitDto
	{
		[Required]
		public int PropertyID { get; set; }

		[Required]
		public int UnitNumber { get; set; }

		public double AreaSqFt { get; set; }

		public int BedroomCount { get; set; }

		public decimal BasePrice { get; set; }

		public string Status { get; set; }
	}
}
