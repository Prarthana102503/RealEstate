using RealEstate.Dto.Property;

namespace RealEstate.Services.Property
{
	public interface IPropertyService
	{
		Task<List<PropertyDto>> GetAllProperties();

		Task<PropertyDto> GetPropertyById(int id);

		Task<PropertyDto> CreateProperty(CreatePropertyDto dto);

		Task<PropertyDto> UpdateProperty(int id, UpdatePropertyDto dto);

		Task<bool> DeleteProperty(int id);
	}
}
