using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionClinica.Presentation.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class PatientController : ControllerBase
	{
		private readonly IPatientService _patientService;

		public PatientController(IPatientService patientService)
		{
			_patientService = patientService;
		}

		[HttpGet("profile")]
		public async Task<IActionResult> GetProfile()
		{
			var userId = Guid.NewGuid();
			//var userId = User.GetUserId();
			//var result = await _patientService.GetProfileAsync(userId);
			return Ok(userId);
		}

		[HttpPut("profile")]
		public async Task<IActionResult> UpdateProfile(UpdatePatientRequestDto dto)
		{
			var userId = Guid.NewGuid();
			//var userId = User.GetUserId();
			//await _patientService.UpdateProfileAsync(userId, dto);
			return NoContent();
		}
	}
}