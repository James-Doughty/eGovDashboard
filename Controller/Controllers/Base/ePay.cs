using Controller;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Controller
{
	[Route("api")]
	[ApiController]
	public partial class ePay : ControllerBase
	{
		private readonly ILogger<ePay> __logger;
		/// Add a reference to the interface
		private readonly BusinessObjectLayer.IePay __ref;
		/// <summary>
		/// Create the constructor with dependency injection
		/// </summary>
		/// <param name="__ref">The interface reference</param>
		public ePay(ILogger<ePay> __logger,BusinessObjectLayer.IePay __ref)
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
		[HttpPost, Route("[controller]/Process_Profile")]
		public async Task<IActionResult> Process_Profile(
		[FromQuery] string? id
		)
		{
			try
			{
				return Ok(await __ref.Process_Profile(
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
		/// <param name="profilePayment"></param>
		/// <returns></returns>
		[Authorize(AuthenticationSchemes = "Bearer")]
		[HttpPost, Route("[controller]/Generate_ePay_Link")]
		public async Task<IActionResult> Generate_ePay_Link(
		[FromBody] Model.Profile_Payment profilePayment
		)
		{
			try
			{
				return Ok(await __ref.Generate_ePay_Link(
				profilePayment:profilePayment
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
