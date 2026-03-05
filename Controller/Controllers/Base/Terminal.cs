using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class Terminal : ControllerBase
	{
		private readonly ILogger<Terminal> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.ITerminal __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public Terminal(ILogger<Terminal> __logger,BusinessObjectLayer.ITerminal __ref)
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
		/// <param name="merchant_Id"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_Merchant_Id")]
		public async Task<IActionResult> By_Merchant_Id(
		[FromQuery] int? merchant_Id
		)
		{
			try
			{
				return Ok(await __ref.By_Merchant_Id(
				merchant_Id:merchant_Id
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
		/// <param name="tid"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/By_TID")]
		public async Task<IActionResult> By_TID(
		[FromQuery] string? tid
		)
		{
			try
			{
				return Ok(await __ref.By_TID(
				tid:tid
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
		[FromBody] Model.Terminal __data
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
