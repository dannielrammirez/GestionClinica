using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionClinica.Presentation.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class DoctorController : ControllerBase
	{
		private readonly IDoctorService _doctorService;

		public DoctorController(IDoctorService doctorService)
		{
			_doctorService = doctorService;
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var result = await _doctorService.GetByIdAsync(id);
			return Ok(result);
		}

		[HttpPost("search")]
		public async Task<IActionResult> Search(DoctorSearchFilterDto filter)
		{
			var result = await _doctorService.SearchAsync(filter);
			return Ok(result);
		}

		[HttpGet("{doctorId}/schedule")]
		public async Task<IActionResult> GetSchedule(Guid doctorId)
		{
			var result = await _doctorService.GetDoctorScheduleAsync(doctorId);
			return Ok(result);
		}
	}
}