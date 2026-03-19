using RealEstate.Dto.VendorAssignment;
using RealEstate.Models;
using Microsoft.EntityFrameworkCore;

namespace RealEstate.Services.VendorAssignment
{
	public class VendorAssignmentService : IVendorAssignmentService
	{
		private readonly RealEstateContext _context;

		public VendorAssignmentService(RealEstateContext context)
		{
			_context = context;
		}

		public async Task<VendorAssignmentDto> AssignVendor(CreateVendorAssignmentDto dto)
		{
			var request = await _context.MaintenanceRequests.FindAsync(dto.RequestID);

			if (request == null)
				throw new Exception("Maintenance request not found");

			var assignment = new VendorAssignmentModel
			{
				RequestID = dto.RequestID,
				VendorName = dto.VendorName,
				AssignedDate = DateTime.Now
			};

			_context.VendorAssignments.Add(assignment);

			request.Status = "Assigned";

			await _context.SaveChangesAsync();

			return new VendorAssignmentDto
			{
				AssignmentID = assignment.AssignmentID,
				RequestID = assignment.RequestID,
				VendorName = assignment.VendorName,
				AssignedDate = assignment.AssignedDate,
				CompletionDate = assignment.CompletionDate,
				Cost = assignment.Cost
			};
		}

		public async Task<List<VendorAssignmentDto>> GetAssignments()
		{
			return await _context.VendorAssignments
			.Select(a => new VendorAssignmentDto
			{
				AssignmentID = a.AssignmentID,
				RequestID = a.RequestID,
				VendorName = a.VendorName,
				AssignedDate = a.AssignedDate,
				CompletionDate = a.CompletionDate,
				Cost = a.Cost
			}).ToListAsync();
		}

		public async Task<VendorAssignmentDto> GetAssignmentById(int id)
		{
			var assignment = await _context.VendorAssignments.FindAsync(id);

			if (assignment == null)
				return null;

			return new VendorAssignmentDto
			{
				AssignmentID = assignment.AssignmentID,
				RequestID = assignment.RequestID,
				VendorName = assignment.VendorName,
				AssignedDate = assignment.AssignedDate,
				CompletionDate = assignment.CompletionDate,
				Cost = assignment.Cost
			};
		}

		public async Task<VendorAssignmentDto> UpdateAssignment(int id, UpdateVendorAssignmentDto dto)
		{
			var assignment = await _context.VendorAssignments.FindAsync(id);

			if (assignment == null)
				return null;

			assignment.CompletionDate = dto.CompletionDate;
			assignment.Cost = dto.Cost;

			var request = await _context.MaintenanceRequests.FindAsync(assignment.RequestID);

			if (request != null)
				request.Status = "Completed";

			await _context.SaveChangesAsync();

			return new VendorAssignmentDto
			{
				AssignmentID = assignment.AssignmentID,
				RequestID = assignment.RequestID,
				VendorName = assignment.VendorName,
				AssignedDate = assignment.AssignedDate,
				CompletionDate = assignment.CompletionDate,
				Cost = assignment.Cost
			};
		}

		public async Task<bool> DeleteAssignment(int id)
		{
			var assignment = await _context.VendorAssignments.FindAsync(id);

			if (assignment == null)
				return false;

			_context.VendorAssignments.Remove(assignment);
			await _context.SaveChangesAsync();

			return true;
		}
	}
}
