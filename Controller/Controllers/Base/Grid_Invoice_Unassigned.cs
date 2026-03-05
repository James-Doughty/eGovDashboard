using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Grid_Invoice_Unassigned : ControllerBase
	{
		private readonly ILogger<Grid_Invoice_Unassigned> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IGrid_Invoice_Unassigned __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Grid_Invoice_Unassigned(ILogger<Grid_Invoice_Unassigned> __logger,BusinessObjectLayer.IGrid_Invoice_Unassigned __ref)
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
		[HttpPost, Route("[controller]/grid_Invoice_Unassigned")]
		public async Task<IActionResult> grid_Invoice_Unassigned(
		)
		{
			try
			{
				return Ok(await __ref.grid_Invoice_Unassigned(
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
