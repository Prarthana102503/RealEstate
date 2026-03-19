using RealEstate.Dto.SiteVisit;

namespace RealEstate.Services.SiteVisit
{
	public interface ISiteVisitService
	{
		Task<List<SiteVisitDto>> GetAllVisits();

		Task<SiteVisitDto> GetVisitById(int id);

		Task<SiteVisitDto> CreateVisit(CreateSiteVisitDto dto);

		Task<SiteVisitDto> UpdateVisit(int id, UpdateSiteVisitDto dto);

		Task<bool> DeleteVisit(int id);
	}
}
