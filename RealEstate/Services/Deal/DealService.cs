using Humanizer;
using Microsoft.EntityFrameworkCore;
using RealEstate.Dto.Deal;
using RealEstate.Models;

namespace RealEstate.Services.Deal
{
	public class DealService : IDealService
	{
		private readonly RealEstateContext _context;

		public DealService(RealEstateContext context)
		{
			_context = context;
		}

		public async Task<List<DealDto>> GetAllDeals()
		{
			return await _context.Deals
			.Select(d => new DealDto
			{
				DealID = d.DealID,
				LeadID = d.LeadID,
				UnitID = d.UnitID,
				DealType = d.DealType,
				AgreedValue = d.AgreedValue,
				ExpectedClosureDate = d.ExpectedClosureDate,
				Status = d.Status
			}).ToListAsync();
		}

		public async Task<DealDto> GetDealById(int id)
		{
			var deal = await _context.Deals.FindAsync(id);

			if (deal == null)
				return null;

			return new DealDto
			{
				DealID = deal.DealID,
				LeadID = deal.LeadID,
				UnitID = deal.UnitID,
				DealType = deal.DealType,
				AgreedValue = deal.AgreedValue,
				ExpectedClosureDate = deal.ExpectedClosureDate,
				Status = deal.Status
			};
		}

		public async Task<DealDto> CreateDeal(CreateDealDto dto)
		{
			var deal = new DealModel
			{
				LeadID = dto.LeadID,
				UnitID = dto.UnitID,
				DealType = dto.DealType,
				AgreedValue = dto.AgreedValue,
				ExpectedClosureDate = dto.ExpectedClosureDate,
				Status = "Open"
			};

			_context.Deals.Add(deal);
			var lead = await _context.Leads.FindAsync(dto.LeadID);

			if (lead != null)
			{
				lead.Status = "Negotiating";
			}
			await _context.SaveChangesAsync();

			return new DealDto
			{
				DealID = deal.DealID,
				LeadID = deal.LeadID,
				UnitID = deal.UnitID,
				DealType = deal.DealType,
				AgreedValue = deal.AgreedValue,
				ExpectedClosureDate = deal.ExpectedClosureDate,
				Status = deal.Status
			};
		}

		public async Task<DealDto> UpdateDeal(int id, UpdateDealDto dto)
		{
			var deal = await _context.Deals.FindAsync(id);

			if (deal == null)
				return null;

			deal.UnitID = dto.UnitID;
			deal.DealType = dto.DealType;
			deal.AgreedValue = dto.AgreedValue;
			deal.ExpectedClosureDate = dto.ExpectedClosureDate;
			deal.Status = dto.Status;

			var lead = await _context.Leads.FindAsync(deal.LeadID);

			if (lead != null)
			{
				if (dto.Status == "Open")
					lead.Status = "Negotiating";

				else  if (dto.Status == "Booked")
					lead.Status = "Closed";

				else if (dto.Status == "Cancelled")
					lead.Status = "Lost";
			}

			await _context.SaveChangesAsync();

			return new DealDto
			{
				DealID = deal.DealID,
				LeadID = deal.LeadID,
				UnitID = deal.UnitID,
				DealType = deal.DealType,
				AgreedValue = deal.AgreedValue,
				ExpectedClosureDate = deal.ExpectedClosureDate,
				Status = deal.Status
			};
		}

		public async Task<bool> DeleteDeal(int id)
		{
			var deal = await _context.Deals.FindAsync(id);

			if (deal == null)
				return false;

			_context.Deals.Remove(deal);
			await _context.SaveChangesAsync();

			return true;
		}
	}
}
