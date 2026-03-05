using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Control_Page_Access : ControllerBase
	{
		private readonly ILogger<Control_Page_Access> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IControl_Page_Access __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Control_Page_Access(ILogger<Control_Page_Access> __logger,BusinessObjectLayer.IControl_Page_Access __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="role_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Role_Id")]
		public async Task<IActionResult> By_Role_Id(
		[FromQuery] int? role_Id
		)
		{
			try
			{
				return Ok(await __ref.By_Role_Id(
				role_Id:role_Id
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
		/// <param name="data"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Save")]
		public async Task<IActionResult> Save(
		[FromBody] Model.Role_Control_Page_Access data
		)
		{
			try
			{
				return Ok(await __ref.Save(
				data:data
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
