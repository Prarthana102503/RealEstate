using RealEstate.Dto.Renewal;

namespace RealEstate.Services.Renewal
{
	public interface IRenewalService
	{
		Task<List<RenewalDto>> GetAllRenewals();

		Task<RenewalDto> GetRenewalById(int id);

		Task<RenewalDto> CreateRenewal(CreateRenewalDto dto);

		Task<RenewalDto> UpdateRenewal(int id, UpdateRenewalDto dto);

		Task<bool> DeleteRenewal(int id);
	}
}
