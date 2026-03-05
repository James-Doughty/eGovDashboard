using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Iotp_Transaction_Comments : ControllerBase
	{
		private readonly ILogger<Iotp_Transaction_Comments> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IIotp_Transaction_Comments __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Iotp_Transaction_Comments(ILogger<Iotp_Transaction_Comments> __logger,BusinessObjectLayer.IIotp_Transaction_Comments __ref)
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
		[HttpPost, Route("[controller]/Delete")]
		public async Task<IActionResult> Delete(
		[FromQuery] int? id
		)
		{
			try
			{
				return Ok(await __ref.Delete(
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
		/// <param name="__data"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Save")]
		public async Task<IActionResult> Save(
		[FromBody] Model.Iotp_Transaction_Comments __data
		)
		{
			try
			{
				return Ok(await __ref.Save(
				__data:__data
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
