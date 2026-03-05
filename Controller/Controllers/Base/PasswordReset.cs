using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class PasswordReset : ControllerBase
	{
		private readonly ILogger<PasswordReset> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.Login.IPasswordReset __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public PasswordReset(ILogger<PasswordReset> __logger,BusinessObjectLayer.Login.IPasswordReset __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="token"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/InvalidateToken")]
		public async Task<IActionResult> InvalidateToken(
		[FromQuery] string? token
		)
		{
			try
			{
				return Ok(await __ref.InvalidateToken(
				token:token
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="token"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/ValidateToken")]
		public async Task<IActionResult> ValidateToken(
		[FromQuery] string? token
		)
		{
			try
			{
				return Ok(await __ref.ValidateToken(
				token:token
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="password"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Password_Used_Before")]
		public async Task<IActionResult> Password_Used_Before(
		[FromQuery] string? password
		)
		{
			try
			{
				return Ok(await __ref.Password_Used_Before(
				password:password
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="account"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/Reset")]
		public async Task<IActionResult> Reset(
		[FromQuery] string? account
		)
		{
			try
			{
				return Ok(await __ref.Reset(
				account:account
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="new_password"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Update_Password")]
		public async Task<IActionResult> Update_Password(
		[FromQuery] string new_password
		)
		{
			try
			{
				return Ok(await __ref.Update_Password(
				new_password:new_password
				));
			}
			catch(Exception ex)
			{
				__logger.LogError(ex,"An error occurred while processing the request.");
				return StatusCode(500, "An error occurred.");
			}
		}

	}
}
