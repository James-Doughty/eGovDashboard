using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Configuration : ControllerBase
	{
		private readonly ILogger<Configuration> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IConfiguration __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Configuration(ILogger<Configuration> __logger,BusinessObjectLayer.IConfiguration __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Report_Render")]
		public async Task<IActionResult> Report_Render(
		)
		{
			try
			{
				return Ok(await __ref.Report_Render(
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
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Report_Viewer")]
		public async Task<IActionResult> Report_Viewer(
		)
		{
			try
			{
				return Ok(await __ref.Report_Viewer(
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
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Default_Service_Fee")]
		public async Task<IActionResult> Default_Service_Fee(
		)
		{
			try
			{
				return Ok(await __ref.Default_Service_Fee(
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
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Inactivity_Timeout")]
		public async Task<IActionResult> Inactivity_Timeout(
		)
		{
			try
			{
				return Ok(await __ref.Inactivity_Timeout(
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
