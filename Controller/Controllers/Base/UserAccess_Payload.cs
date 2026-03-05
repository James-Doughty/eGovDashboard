using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class UserAccess_Payload : ControllerBase
	{
		private readonly ILogger<UserAccess_Payload> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IUserAccess_Payload __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public UserAccess_Payload(ILogger<UserAccess_Payload> __logger,BusinessObjectLayer.IUserAccess_Payload __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="userId"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/userAccess_Payload")]
		public async Task<IActionResult> userAccess_Payload(
		[FromQuery] int? userId
		)
		{
			try
			{
				return Ok(await __ref.userAccess_Payload(
				userId:userId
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
