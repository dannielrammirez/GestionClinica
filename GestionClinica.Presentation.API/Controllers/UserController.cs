using GestionClinica.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionClinica.Presentation.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class UserController : ControllerBase
	{
		private readonly IUserService _userService;

		public UserController(IUserService userService)
		{
			_userService = userService;
		}

		[HttpGet]
		public async Task<IActionResult> GetAll()
		{
			var users = await _userService.GetAllAsync();
			return Ok(users);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetById(Guid id)
		{
			var user = await _userService.GetByIdAsync(id);
			return Ok(user);
		}

		[HttpPatch("{id}/toggle-block")]
		public async Task<IActionResult> ToggleBlock(Guid id)
		{
			await _userService.ToggleBlockAsync(id);
			return NoContent();
		}
	}
}