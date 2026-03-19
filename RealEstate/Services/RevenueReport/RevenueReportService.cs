using RealEstate.Dto.RevenueReport;
using RealEstate.Models;
using Microsoft.EntityFrameworkCore;

namespace RealEstate.Services.RevenueReport
{
	public class RevenueReportService : IRevenueReportService
	{
		private readonly RealEstateContext _context;

		public RevenueReportService(RealEstateContext context)
		{
			_context = context;
		}

		public async Task<RevenueReportDto> GenerateReport(CreateRevenueReportDto dto)
		{
			var report = new RevenueReportModel
			{
				Scope = dto.Scope,
				Metrics = dto.Metrics,
				GeneratedDate = DateTime.Now
			};

			_context.RevenueReports.Add(report);

			await _context.SaveChangesAsync();

			return new RevenueReportDto
			{
				ReportID = report.ReportID,
				Scope = report.Scope,
				Metrics = report.Metrics,
				GeneratedDate = report.GeneratedDate
			};
		}

		public async Task<List<RevenueReportDto>> GetReports()
		{
			return await _context.RevenueReports
			.Select(r => new RevenueReportDto
			{
				ReportID = r.ReportID,
				Scope = r.Scope,
				Metrics = r.Metrics,
				GeneratedDate = r.GeneratedDate
			})
			.ToListAsync();
		}

		public async Task<RevenueReportDto> GetReportById(int id)
		{
			var report = await _context.RevenueReports.FindAsync(id);

			if (report == null)
				return null;

			return new RevenueReportDto
			{
				ReportID = report.ReportID,
				Scope = report.Scope,
				Metrics = report.Metrics,
				GeneratedDate = report.GeneratedDate
			};
		}

		public async Task<bool> DeleteReport(int id)
		{
			var report = await _context.RevenueReports.FindAsync(id);

			if (report == null)
				return false;

			_context.RevenueReports.Remove(report);

			await _context.SaveChangesAsync();

			return true;
		}
	}
}
