using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Dto.Contract;
using RealEstate.Services.Contract;

namespace RealEstate.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class ContractController : ControllerBase
	{
		private readonly IContractService _contractService;

		public ContractController(IContractService contractService)
		{
			_contractService = contractService;
		}

		[Authorize]
		[HttpGet]
		public async Task<IActionResult> GetAllContracts()
		{
			var contracts = await _contractService.GetAllContracts();
			return Ok(contracts);
		}

		[Authorize]
		[HttpGet("{id}")]
		public async Task<IActionResult> GetContractById(int id)
		{
			var contract = await _contractService.GetContractById(id);

			if (contract == null)
				return NotFound("Contract not found");

			return Ok(contract);
		}

		[Authorize(Roles = "Agent,Admin")]
		[HttpPost]
		public async Task<IActionResult> CreateContract(CreateContractDto dto)
		{
			var contract = await _contractService.CreateContract(dto);
			return Ok(contract);
		}

		[Authorize(Roles = "Agent,Admin")]
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateContract(int id, UpdateContractDto dto)
		{
			var contract = await _contractService.UpdateContract(id, dto);

			if (contract == null)
				return NotFound("Contract not found");

			return Ok(contract);
		}

		[Authorize(Roles = "Admin")]
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteContract(int id)
		{
			var result = await _contractService.DeleteContract(id);

			if (!result)
				return NotFound("Contract not found");

			return Ok("Contract deleted successfully");
		}
	}
}
