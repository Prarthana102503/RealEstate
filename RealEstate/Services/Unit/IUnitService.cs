using RealEstate.Dto.Unit;

namespace RealEstate.Services.Unit
{
	public interface IUnitService
	{
		Task<List<UnitDto>> GetAllUnits();

		Task<UnitDto> GetUnitById(int id);

		Task<UnitDto> CreateUnit(CreateUnitDto dto);

		Task<UnitDto> UpdateUnit(int id, UpdateUnitDto dto);

		Task<bool> DeleteUnit(int id);
	}
}
