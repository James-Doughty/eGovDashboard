using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Login : ControllerBase
	{
		private readonly ILogger<Login> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.Login.ILogin __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Login(ILogger<Login> __logger,BusinessObjectLayer.Login.ILogin __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="login"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/ValidateForms")]
		public async Task<IActionResult> ValidateForms(
		[FromBody] Model.Forms_Login login
		)
		{
			try
			{
				return Ok(await __ref.ValidateForms(
				login:login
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
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/ValidateAzure")]
		public async Task<IActionResult> ValidateAzure(
		)
		{
			try
			{
				return Ok(await __ref.ValidateAzure(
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
		/// <param name="login"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/ValidateGoogle")]
		public async Task<IActionResult> ValidateGoogle(
		[FromBody] Model.Google_Login login
		)
		{
			try
			{
				return Ok(await __ref.ValidateGoogle(
				login:login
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
