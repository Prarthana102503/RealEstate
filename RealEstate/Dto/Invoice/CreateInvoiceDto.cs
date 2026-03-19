using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.Invoice
{
	public class CreateInvoiceDto
	{
		[Required]
		public int ContractID { get; set; }

		[Required]
		public string Period { get; set; }

		[Required]
		public decimal Amount { get; set; }

		[Required]
		public DateTime DueDate { get; set; }
	}
}
