using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Profile : ControllerBase
	{
		private readonly ILogger<Profile> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IProfile __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Profile(ILogger<Profile> __logger,BusinessObjectLayer.IProfile __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="profile_Request"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Store")]
		public async Task<IActionResult> Store(
		[FromBody] Model.Profile_Request profile_Request
		)
		{
			try
			{
				return Ok(await __ref.Store(
				profile_Request:profile_Request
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
		/// <param name="profileId"></param>
		/// <param name="accountId"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/UnStore")]
		public async Task<IActionResult> UnStore(
		[FromQuery] string? profileId,
		[FromQuery] int? accountId
		)
		{
			try
			{
				return Ok(await __ref.UnStore(
				profileId:profileId,
				accountId:accountId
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
		/// <param name="profile_Request"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Make_Payment")]
		public async Task<IActionResult> Make_Payment(
		[FromBody] Model.Profile_Payment_Request profile_Request
		)
		{
			try
			{
				return Ok(await __ref.Make_Payment(
				profile_Request:profile_Request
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
