using RealEstate.Models;
using static RealEstate.Dto.Amenity.UpdateAmenityDto;
using Microsoft.EntityFrameworkCore;
using RealEstate.Dto.Amenity;

namespace RealEstate.Services.Amenity
{
	public class AmenityService : IAmenityService
	{
		private readonly RealEstateContext _context;

		public AmenityService(RealEstateContext context)
		{
			_context = context;
		}

		public async Task<List<AmenityDto>> GetAllAmenities()
		{
			return await _context.Amenities
			.Select(a => new AmenityDto
			{
				AmenityID = a.AmenityID,
				PropertyID = a.PropertyID,
				Name = a.Name,
				Description = a.Description
			})
			.ToListAsync();
		}

		public async Task<AmenityDto> GetAmenityById(int id)
		{
			var amenity = await _context.Amenities.FindAsync(id);

			if (amenity == null)
				return null;

			return new AmenityDto
			{
				AmenityID = amenity.AmenityID,
				PropertyID = amenity.PropertyID,
				Name = amenity.Name,
				Description = amenity.Description
			};
		}

		public async Task<AmenityDto> CreateAmenity(CreateAmenityDto dto)
		{
			var amenity = new AmenityModel
			{
				PropertyID = dto.PropertyID,
				Name = dto.Name,
				Description = dto.Description
			};

			_context.Amenities.Add(amenity);
			await _context.SaveChangesAsync();

			return new AmenityDto
			{
				AmenityID = amenity.AmenityID,
				PropertyID = amenity.PropertyID,
				Name = amenity.Name,
				Description = amenity.Description
			};
		}

		public async Task<AmenityDto> UpdateAmenity(int id, UpdateAmenityDto dto)
		{
			var amenity = await _context.Amenities.FindAsync(id);

			if (amenity == null)
				return null;

			amenity.Name = dto.Name;
			amenity.Description = dto.Description;

			await _context.SaveChangesAsync();

			return new AmenityDto
			{
				AmenityID = amenity.AmenityID,
				PropertyID = amenity.PropertyID,
				Name = amenity.Name,
				Description = amenity.Description
			};
		}

		public async Task<bool> DeleteAmenity(int id)
		{
			var amenity = await _context.Amenities.FindAsync(id);

			if (amenity == null)
				return false;

			_context.Amenities.Remove(amenity);
			await _context.SaveChangesAsync();

			return true;
		}
	}
}
