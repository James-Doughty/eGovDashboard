using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Twilio : ControllerBase
	{
		private readonly ILogger<Twilio> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.ITwilio __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Twilio(ILogger<Twilio> __logger,BusinessObjectLayer.ITwilio __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="to"></param>
		/// <param name="channel"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/SendVerificationCode")]
		public async Task<IActionResult> SendVerificationCode(
		[FromQuery] string to,
		[FromQuery] string channel
		)
		{
			try
			{
				return Ok(await __ref.SendVerificationCode(
				to:to,
				channel:channel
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
		/// <param name="to"></param>
		/// <param name="code"></param>
		/// <param name="sid"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/VerifyCode")]
		public async Task<IActionResult> VerifyCode(
		[FromQuery] string to,
		[FromQuery] string code,
		[FromQuery] string sid
		)
		{
			try
			{
				return Ok(await __ref.VerifyCode(
				to:to,
				code:code,
				sid:sid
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
