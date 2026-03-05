using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class User_Payload : ControllerBase
	{
		private readonly ILogger<User_Payload> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.UserAccount.IUser_Payload __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public User_Payload(ILogger<User_Payload> __logger,BusinessObjectLayer.UserAccount.IUser_Payload __ref)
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
		[HttpPost, Route("[controller]/GetUser")]
		public async Task<IActionResult> GetUser(
		)
		{
			try
			{
				return Ok(await __ref.GetUser(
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
		/// <param name="userNavigationBar"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Save")]
		public async Task<IActionResult> Save(
		[FromBody] Model.UserNavigationBar? userNavigationBar
		)
		{
			try
			{
				return Ok(await __ref.Save(
				userNavigationBar:userNavigationBar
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
