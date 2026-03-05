using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Iotp_Brand : ControllerBase
	{
		private readonly ILogger<Iotp_Brand> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IIotp_Brand __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Iotp_Brand(ILogger<Iotp_Brand> __logger,BusinessObjectLayer.IIotp_Brand __ref)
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
		/// <param name="id"></param>
		/// <param name="user_Id_Stamp"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Delete")]
		public async Task<IActionResult> Delete(
		[FromQuery] int? id,
		[FromQuery] int? user_Id_Stamp
		)
		{
			try
			{
				return Ok(await __ref.Delete(
				id:id,
				user_Id_Stamp:user_Id_Stamp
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

		/// <summary>
		/// Call the method
		/// </summary>
		/// <param name="__data"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Save")]
		public async Task<IActionResult> Save(
		[FromBody] Model.Iotp_Brand __data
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
