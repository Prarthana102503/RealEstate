using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace RealEstate.Models
{
	public class AmenityModel
	{
		[Key]
		public int AmenityID { get; set; }

		[ForeignKey("PropertyModel")]
		public int PropertyID { get; set; }
		public PropertyModel PropertyModel { get; set; }

		public string Name { get; set; }
		public string Description { get; set; }

	

	}
}
