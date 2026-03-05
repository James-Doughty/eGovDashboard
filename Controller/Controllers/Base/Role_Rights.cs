using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Role_Rights : ControllerBase
	{
		private readonly ILogger<Role_Rights> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IRole_Rights __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Role_Rights(ILogger<Role_Rights> __logger,BusinessObjectLayer.IRole_Rights __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="roleId"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Role_Id")]
		public async Task<IActionResult> By_Role_Id(
		[FromQuery] int? roleId
		)
		{
			try
			{
				return Ok(await __ref.By_Role_Id(
				roleId:roleId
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
