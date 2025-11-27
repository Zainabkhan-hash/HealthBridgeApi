using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using Models.Interfaces;
using Models.Models;
using System.Net;

namespace HealthBridgeApi.Controllers
{
	[EnableCors("AllowAll")]
	[Route("api/[controller]")]
	[ApiController]
	public class AuthenticationController : ControllerBase
	{
		private readonly IAuthentication _auth;
		public AuthenticationController(IAuthentication authentication) {
		_auth=authentication;
		}
		[HttpPost]
		[AllowAnonymous]
		[Route("login")]
		public IActionResult Auth( UserLogin obj)
		{
			try
			{
				var u = _auth.AuthUser(obj.Email, obj.Password);
				
					return Ok(u);
							
			}
			catch (Exception ex)
			{
				return BadRequest(ex);
			}
		}

	}


}
