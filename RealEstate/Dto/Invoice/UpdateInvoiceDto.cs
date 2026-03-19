using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.Invoice
{
	public class UpdateInvoiceDto
	{
		[Required]
		public string Status { get; set; }
	}
}
