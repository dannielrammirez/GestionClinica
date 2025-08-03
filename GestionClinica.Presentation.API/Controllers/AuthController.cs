using GestionClinica.Application.Dtos;
using GestionClinica.Application.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace GestionClinica.Presentation.API.Controllers
{
	[ApiController]
	[Route("api/[controller]")]
	public class AuthController : ControllerBase
	{
		private readonly IAuthService _authService;

		public AuthController(IAuthService authService)
		{
			_authService = authService;
		}

		[HttpPost("register")]
		public async Task<IActionResult> Register(RegisterUserRequestDto dto)
		{
			var result = await _authService.RegisterAsync(dto);
			return Ok(result);
		}

		[HttpPost("login")]
		public async Task<IActionResult> Login(LoginRequestDto dto)
		{
			var result = await _authService.LoginAsync(dto);
			return Ok(result);
		}

		[HttpPost("refresh-token")]
		public async Task<IActionResult> RefreshToken([FromBody] string refreshToken)
		{
			var result = await _authService.RefreshTokenAsync(refreshToken);
			return Ok(result);
		}

		[HttpGet("me")]
		public async Task<IActionResult> GetCurrentUser()
		{
			var userId = Guid.NewGuid();
			//var userId = User.GetUserId();
			var result = await _authService.GetCurrentUserAsync(userId);
			return Ok(result);
		}
	}
}
