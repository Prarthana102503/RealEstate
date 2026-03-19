using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealEstate.Dto.Lead;
using RealEstate.Services.Lead;

namespace RealEstate.Controllers
{
	[Route("api/[controller]")]
	[ApiController]
	public class LeadController : ControllerBase
	{
		private readonly ILeadService _leadService;

		public LeadController(ILeadService leadService)
		{
			_leadService = leadService;
		}

		[Authorize]
		[HttpGet]
		public async Task<IActionResult> GetAllLeads()
		{
			var leads = await _leadService.GetAllLeads();
			return Ok(leads);
		}

		[Authorize(Roles = "Admin , Agent" )]
		[HttpGet("{id}")]
		public async Task<IActionResult> GetLeadById(int id)
		{
			var lead = await _leadService.GetLeadById(id);

			if (lead == null)
				return NotFound("Lead not found");

			return Ok(lead);
		}

		[Authorize(Roles = "Admin , Agent ")]
		[HttpPost]
		public async Task<IActionResult> CreateLead(CreateLeadDto dto)
		{
			var lead = await _leadService.CreateLead(dto);
			if(lead != null)
			{
				return Ok(lead);
			}
			
			return BadRequest("User Not Found , Enter a vaild email");
			
		}

		[Authorize(Roles = "Admin")]
		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateLead(int id, UpdateLeadDto dto)
		{
			var lead = await _leadService.UpdateLead(id, dto);

			if (lead == null)
				return NotFound("Lead not found");

			return Ok(lead);
		}

		[Authorize(Roles = "Admin")]
		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteLead(int id)
		{
			var result = await _leadService.DeleteLead(id);

			if (!result)
				return NotFound("Lead not found");

			return Ok("Lead deleted successfully");
		}
	}
}

