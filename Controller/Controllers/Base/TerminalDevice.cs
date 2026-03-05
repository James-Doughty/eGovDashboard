using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class TerminalDevice : ControllerBase
	{
		private readonly ILogger<TerminalDevice> __logger;
		/// Add a reference to the interface
		private BusinessObjectLayer.ITerminalDevice __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public TerminalDevice(ILogger<TerminalDevice> __logger,BusinessObjectLayer.ITerminalDevice __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="accountTypeId"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Captcha")]
		[HttpPost, Route("[controller]/ListTerminals")]
		public async Task<IActionResult> ListTerminals(
		[FromQuery] int accountTypeId
		)
		{
			try
			{
				return Ok(await __ref.ListTerminals(
				accountTypeId:accountTypeId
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
