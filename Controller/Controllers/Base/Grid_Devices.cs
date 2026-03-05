using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Grid_Devices : ControllerBase
	{
		private readonly ILogger<Grid_Devices> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IGrid_Devices __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Grid_Devices(ILogger<Grid_Devices> __logger,BusinessObjectLayer.IGrid_Devices __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="hsn"></param>
		/// <param name="referenceName"></param>
		/// <param name="accountTypeId"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/grid_Devices")]
		public async Task<IActionResult> grid_Devices(
		[FromQuery] string? hsn,
		[FromQuery] string? referenceName,
		[FromQuery] int? accountTypeId
		)
		{
			try
			{
				return Ok(await __ref.grid_Devices(
				hsn:hsn,
				referenceName:referenceName,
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
