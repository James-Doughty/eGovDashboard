using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Grid_Profile : ControllerBase
	{
		private readonly ILogger<Grid_Profile> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IGrid_Profile __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Grid_Profile(ILogger<Grid_Profile> __logger,BusinessObjectLayer.IGrid_Profile __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="first_Name"></param>
		/// <param name="last_Name"></param>
		/// <param name="profileId"></param>
		/// <param name="user_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Search")]
		public async Task<IActionResult> Search(
		[FromQuery] string? first_Name,
		[FromQuery] string? last_Name,
		[FromQuery] string? profileId,
		[FromQuery] int? user_Id
		)
		{
			try
			{
				return Ok(await __ref.Search(
				first_Name:first_Name,
				last_Name:last_Name,
				profileId:profileId,
				user_Id:user_Id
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
