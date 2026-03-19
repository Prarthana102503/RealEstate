using RealEstate.Dto.Contract;

namespace RealEstate.Services.Contract
{
	public interface IContractService
	{
		Task<List<ContractDto>> GetAllContracts();

		Task<ContractDto> GetContractById(int id);

		Task<ContractDto> CreateContract(CreateContractDto dto);

		Task<ContractDto> UpdateContract(int id, UpdateContractDto dto);

		Task<bool> DeleteContract(int id);
	}
}
