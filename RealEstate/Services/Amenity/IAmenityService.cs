using RealEstate.Dto.Amenity;
using static RealEstate.Dto.Amenity.UpdateAmenityDto;

namespace RealEstate.Services.Amenity
{
	public interface IAmenityService
	{
		Task<List<AmenityDto>> GetAllAmenities();

		Task<AmenityDto> GetAmenityById(int id);

		Task<AmenityDto> CreateAmenity(CreateAmenityDto dto);

		Task<AmenityDto> UpdateAmenity(int id, UpdateAmenityDto dto);

		Task<bool> DeleteAmenity(int id);
	}
}
