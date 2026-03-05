using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Profile_Details : ControllerBase
	{
		private readonly ILogger<Profile_Details> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IProfile_Details __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Profile_Details(ILogger<Profile_Details> __logger,BusinessObjectLayer.IProfile_Details __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="profile_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Profile_Id")]
		public async Task<IActionResult> By_Profile_Id(
		[FromQuery] string? profile_Id
		)
		{
			try
			{
				return Ok(await __ref.By_Profile_Id(
				profile_Id:profile_Id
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
