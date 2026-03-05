using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Dashboard : ControllerBase
	{
		private readonly ILogger<Dashboard> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IDashboard __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Dashboard(ILogger<Dashboard> __logger,BusinessObjectLayer.IDashboard __ref)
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
		[HttpPost, Route("[controller]/User")]
		public async new Task<IActionResult> User(
		)
		{
			try
			{
				return Ok(await __ref.User(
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
