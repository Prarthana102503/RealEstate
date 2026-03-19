using RealEstate.Dto.MaintenanceRequest;

namespace RealEstate.Services.MaintenanceRequest
{
	public interface IMaintenanceRequestService
	{
		Task<MaintenanceRequestDto> CreateRequest(CreateMaintenanceRequestDto dto);
		Task<List<MaintenanceRequestDto>> GetAllRequests();
		Task<MaintenanceRequestDto> GetRequestById(int id);
		Task<MaintenanceRequestDto> UpdateRequestStatus(int id, UpdateMaintenanceRequestDto dto);
		Task<bool> DeleteRequest(int id);
	}
}
