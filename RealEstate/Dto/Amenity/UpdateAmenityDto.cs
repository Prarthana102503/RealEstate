using System.ComponentModel.DataAnnotations;

namespace RealEstate.Dto.Amenity
{
	public class UpdateAmenityDto
	{
			[Required]
			public string Name { get; set; }

			[Required]
			public string Description { get; set; }
		}
	}
