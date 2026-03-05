using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Role : ControllerBase
	{
		private readonly ILogger<Role> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IRole __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Role(ILogger<Role> __logger,BusinessObjectLayer.IRole __ref)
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
		[HttpPost, Route("[controller]/By_User_Id")]
		public async Task<IActionResult> By_User_Id(
		)
		{
			try
			{
				return Ok(await __ref.By_User_Id(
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
