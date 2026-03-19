using RealEstate.Models;
using Microsoft.EntityFrameworkCore;
using RealEstate.Dto.Renewal;

namespace RealEstate.Services.Renewal
{
	public class RenewalService : IRenewalService
	{
		private readonly RealEstateContext _context;

		public RenewalService(RealEstateContext context)
		{
			_context = context;
		}

		public async Task<List<RenewalDto>> GetAllRenewals()
		{
			return await _context.Renewals
			.Select(r => new RenewalDto
			{
				RenewalID = r.RenewalID,
				ContractID = r.ContractID,
				ProposedValue = r.ProposedValue,
				ProposedEndDate = r.ProposedEndDate,
				Status = r.Status
			})
			.ToListAsync();
		}

		public async Task<RenewalDto> GetRenewalById(int id)
		{
			var renewal = await _context.Renewals.FindAsync(id);

			if (renewal == null)
				return null;

			return new RenewalDto
			{
				RenewalID = renewal.RenewalID,
				ContractID = renewal.ContractID,
				ProposedValue = renewal.ProposedValue,
				ProposedEndDate = renewal.ProposedEndDate,
				Status = renewal.Status
			};
		}

		public async Task<RenewalDto> CreateRenewal(CreateRenewalDto dto)
		{
			var renewal = new RenewalModel
			{
				ContractID = dto.ContractID,
				ProposedValue = dto.ProposedValue,
				ProposedEndDate = dto.ProposedEndDate,
				Status = "Offered"
			};

			_context.Renewals.Add(renewal);
			await _context.SaveChangesAsync();

			return new RenewalDto
			{
				RenewalID = renewal.RenewalID,
				ContractID = renewal.ContractID,
				ProposedValue = renewal.ProposedValue,
				ProposedEndDate = renewal.ProposedEndDate,
				Status = renewal.Status
			};
		}

		public async Task<RenewalDto> UpdateRenewal(int id, UpdateRenewalDto dto)
		{
			var renewal = await _context.Renewals.FindAsync(id);

			if (renewal == null)
				return null;

			renewal.ProposedValue = dto.ProposedValue;
			renewal.ProposedEndDate = dto.ProposedEndDate;
			renewal.Status = dto.Status;

			await _context.SaveChangesAsync();

			return new RenewalDto
			{
				RenewalID = renewal.RenewalID,
				ContractID = renewal.ContractID,
				ProposedValue = renewal.ProposedValue,
				ProposedEndDate = renewal.ProposedEndDate,
				Status = renewal.Status
			};
		}

		public async Task<bool> DeleteRenewal(int id)
		{
			var renewal = await _context.Renewals.FindAsync(id);

			if (renewal == null)
				return false;

			_context.Renewals.Remove(renewal);
			await _context.SaveChangesAsync();

			return true;
		}
	}
}
