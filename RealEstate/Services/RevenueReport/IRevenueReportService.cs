using RealEstate.Dto.RevenueReport;

namespace RealEstate.Services.RevenueReport
{
	public interface IRevenueReportService
	{
		Task<RevenueReportDto> GenerateReport(CreateRevenueReportDto dto);

		Task<List<RevenueReportDto>> GetReports();

		Task<RevenueReportDto> GetReportById(int id);

		Task<bool> DeleteReport(int id);
	}
}
