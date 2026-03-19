using RealEstate.Models;
using Microsoft.EntityFrameworkCore;
using RealEstate.Dto.Contract;

namespace RealEstate.Services.Contract
{
	public class ContractService : IContractService
	{
		private readonly RealEstateContext _context;

		public ContractService(RealEstateContext context)
		{
			_context = context;
		}

		public async Task<List<ContractDto>> GetAllContracts()
		{
			return await _context.Contracts
			.Select(c => new ContractDto
			{
				ContractID = c.ContractID,
				DealID = c.DealID,
				ContractType = c.ContractType,
				StartDate = c.StartDate,
				EndDate = c.EndDate,
				ContractValue = c.ContractValue,
				Status = c.Status
			})
			.ToListAsync();
		}

		public async Task<ContractDto> GetContractById(int id)
		{
			var contract = await _context.Contracts.FindAsync(id);

			if (contract == null)
				return null;

			return new ContractDto
			{
				ContractID = contract.ContractID,
				DealID = contract.DealID,
				ContractType = contract.ContractType,
				StartDate = contract.StartDate,
				EndDate = contract.EndDate,
				ContractValue = contract.ContractValue,
				Status = contract.Status
			};
		}

		public async Task<ContractDto> CreateContract(CreateContractDto dto)
		{
			var contract = new ContractModel
			{
				DealID = dto.DealID,
				ContractType = dto.ContractType,
				StartDate = dto.StartDate,
				EndDate = dto.EndDate,
				ContractValue = dto.ContractValue,
				Status = "Active"
			};

			_context.Contracts.Add(contract);
			await _context.SaveChangesAsync();

			return new ContractDto
			{
				ContractID = contract.ContractID,
				DealID = contract.DealID,
				ContractType = contract.ContractType,
				StartDate = contract.StartDate,
				EndDate = contract.EndDate,
				ContractValue = contract.ContractValue,
				Status = contract.Status
			};
		}

		public async Task<ContractDto> UpdateContract(int id, UpdateContractDto dto)
		{
			var contract = await _context.Contracts.FindAsync(id);

			if (contract == null)
				return null;

			contract.ContractType = dto.ContractType;
			contract.StartDate = dto.StartDate;
			contract.EndDate = dto.EndDate;
			contract.ContractValue = dto.ContractValue;
			contract.Status = dto.Status;

			await _context.SaveChangesAsync();

			return new ContractDto
			{
				ContractID = contract.ContractID,
				DealID = contract.DealID,
				ContractType = contract.ContractType,
				StartDate = contract.StartDate,
				EndDate = contract.EndDate,
				ContractValue = contract.ContractValue,
				Status = contract.Status
			};
		}

		public async Task<bool> DeleteContract(int id)
		{
			var contract = await _context.Contracts.FindAsync(id);

			if (contract == null)
				return false;

			_context.Contracts.Remove(contract);
			await _context.SaveChangesAsync();

			return true;
		}
	}
}
