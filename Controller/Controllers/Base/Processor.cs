using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Processor : ControllerBase
	{
		private readonly ILogger<Processor> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IProcessor __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Processor(ILogger<Processor> __logger,BusinessObjectLayer.IProcessor __ref)
		{
			// Assign the local variable with the reference
			this.__ref = __ref;
			this.__logger = __logger;
		}

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Id")]
		public async Task<IActionResult> By_Id(
		[FromQuery] int? id
		)
		{
			try
			{
				return Ok(await __ref.By_Id(
				id:id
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
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/List")]
		public async Task<IActionResult> List(
		)
		{
			try
			{
				return Ok(await __ref.List(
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
