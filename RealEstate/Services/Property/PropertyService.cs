using Microsoft.EntityFrameworkCore.Metadata.Internal;
using RealEstate.Models;
using Microsoft.EntityFrameworkCore;
using RealEstate.Dto.Property;

namespace RealEstate.Services.Property
{
	public class PropertyService:IPropertyService
	{
		private readonly RealEstateContext _context;

		public PropertyService(RealEstateContext context)
		{
			_context = context;
		}

		public async Task<List<PropertyDto>> GetAllProperties()
		{
			return await _context.Properties
			.Select(p => new PropertyDto
			{
				PropertyID = p.PropertyID,
				Name = p.Name,
				Type = p.Type,
				Location = p.Location,
				TotalUnits = p.TotalUnits,
				Status = p.Status
			})
			.ToListAsync();
		}

		public async Task<PropertyDto> GetPropertyById(int id)
		{
			var property = await _context.Properties.FindAsync(id);

			if (property == null)
				return null;

			return new PropertyDto
			{
				PropertyID = property.PropertyID,
				Name = property.Name,
				Type = property.Type,
				Location = property.Location,
				TotalUnits = property.TotalUnits,
				Status = property.Status
			};
		}

		public async Task<PropertyDto> CreateProperty(CreatePropertyDto dto)
		{
			var property = new PropertyModel
			{
				Name = dto.Name,
				Type = dto.Type,
				Location = dto.Location,
				TotalUnits = dto.TotalUnits,
				Status = dto.Status
			};

			_context.Properties.Add(property);
			await _context.SaveChangesAsync();

			return new PropertyDto
			{
				PropertyID = property.PropertyID,
				Name = property.Name,
				Type = property.Type,
				Location = property.Location,
				TotalUnits = property.TotalUnits,
				Status = property.Status
			};
		}

		public async Task<PropertyDto> UpdateProperty(int id, UpdatePropertyDto dto)
		{
			var property = await _context.Properties.FindAsync(id);

			if (property == null)
				return null;

			property.Name = dto.Name;
			property.Type = dto.Type;
			property.Location = dto.Location;
			property.TotalUnits = dto.TotalUnits;
			property.Status = dto.Status;

			await _context.SaveChangesAsync();

			return new PropertyDto
			{
				PropertyID = property.PropertyID,
				Name = property.Name,
				Type = property.Type,
				Location = property.Location,
				TotalUnits = property.TotalUnits,
				Status = property.Status
			};
		}

		public async Task<bool> DeleteProperty(int id)
		{
			var property = await _context.Properties.FindAsync(id);

			if (property == null)
				return false;

			_context.Properties.Remove(property);
			await _context.SaveChangesAsync();

			return true;
		}
	}
}

